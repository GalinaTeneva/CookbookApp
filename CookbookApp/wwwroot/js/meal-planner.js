
//TODO: Refactor the file: Use toaste.js for the notification and put the messages in constants
(() => {
    "use strict";

    const form = document.getElementById("meal-plan-form");
    if (!form)
        return;

    const dateInput = form.querySelector("#planned-date");
    const scheduleButton = form.querySelector("#schedule-meal");
    const cancelButton = form.querySelector("#cancel-planned-meal");
    const status = form.querySelector("#meal-plan-status");
    const token = form.querySelector('input[name="__RequestVerificationToken"]').value;

    const recipeId = Number(form.dataset.recipeId);
    const apiUrl = "/api/Plans";

    let busy = false;
    let checking = false;
    let isPlanned = null;
    let checkController = null;
    let checkVersion = 0;

    function showMessage(message, isError = false) {
        status.textContent = message;
        status.classList.toggle("text-danger", isError);
        status.classList.toggle("text-muted", !isError);
    }

    function updateButtons() {
        const hasDate = dateInput.value !== "" && dateInput.validity.valid;
        const unavailable = busy || checking || !hasDate || isPlanned === null;

        dateInput.disabled = busy;
        scheduleButton.hidden = hasDate && isPlanned === true;
        scheduleButton.disabled = unavailable || isPlanned === true;
        cancelButton.hidden = !hasDate || isPlanned !== true;
        cancelButton.disabled = unavailable || isPlanned !== true;

        form.setAttribute("aria-busy", String(busy || checking));
    }

    async function readError(response, fallback) {
        if (response.status === 401 || response.status === 403)
            return "Your session may have expired. Refresh the page and sign in again.";

        try {
            const problem = await response.json();

            const message = Array.isArray(problem.errors)
                ? problem.errors
                : Object.values(problem.errors || {}).flat();

            return message.join(" ") || problem.title || fallback;
        } catch {
            return fallback;
        }
    }

    async function checkSelectedDate() {
        checkController?.abort();

        const version = ++checkVersion;

        isPlanned = null;
        checking = false;

        if (!dateInput.value || !dateInput.validity.valid) {
            updateButtons()
            showMessage("Select a valid date to plan this recipe.");
            return false;
        }

        const controller = new AbortController();
        checkController = controller;
        checking = true;
        updateButtons();
        showMessage("Checking the selected date...");

        try {
            const url = new URL(`${apiUrl}/status`, window.location.origin);
            url.searchParams.set("recipeId", String(recipeId));
            url.searchParams.set("plannedDate", dateInput.value);

            const response = await fetch(url, {
                credentials: "same-origin",
                redirect: "error",
                cache: "no-store",
                headers: {
                    "Accept": "application/json"
                },
                signal: controller.signal
            });

            if (!response.ok) {
                throw new Error(await readError(
                    response, "Unable to check the meal plan. Select the date again to retry."));
            }

            const result = await response.json();

            if (version !== checkVersion)
                return false;

            if (typeof result.isPlanned !== "boolean")
                throw new Error("The server returned an invalid meal plan status.");

            isPlanned = result.isPlanned;

            showMessage(isPlanned
                ? "This recipe is already planned for the selected date."
                : "This recipe is not planned for the selected date.");

            return true;
        } catch (error) {
            if (version !== checkVersion || error.name === "AbortError")
                return false

            showMessage(error.message || "Unable to check the meal plan.", true);

            return false;
        } finally {
            if (version === checkVersion) {
                checking = false;
                updateButtons();
            }
        }
    }

    async function sendRequest(method, plannedDate) {
        const url = new URL(apiUrl, window.location.origin);
        const options = {
            method,
            credentials: "same-origin",
            redirect: "error",
            headers: {
                "Accept": "application/json",
                "RequestVerificationToken": token
            }
        };

        if (method === "POST") {
            options.headers["Content-Type"] = "application/json";
            options.body = JSON.stringify({ recipeId, plannedDate });
        } else {
            url.searchParams.set("recipeId", String(recipeId));
            url.searchParams.set("plannedDate", plannedDate);
        }

        return fetch(url, options);
    }

    async function changePlan(shouldSchedule) {
        if (busy || checking || isPlanned === null || !form.reportValidity()) {
            return;
        }

        if (shouldSchedule === isPlanned) {
            return;
        }

        const plannedDate = dateInput.value;
        busy = true;
        updateButtons()
        showMessage(shouldSchedule ? "Planning meal..." : "Cancelling meal...");

        try {
            const response = await sendRequest(
                shouldSchedule ? "POST" : "DELETE",
                plannedDate
            );

            if (!response.ok) {
                throw new Error(await readError(response, "The meal plan could not be updated."));
            }

            isPlanned = shouldSchedule;

            showMessage(shouldSchedule ? "Meal planned successfully." : "Planned meal cancelled.")

        } catch (error) {
            const refreshed = await checkSelectedDate();

            if (refreshed) {
                showMessage(
                    `${error.message} The meal plan status has been refreshed.`,
                    true
                );
            }
        } finally {
            busy = false;
            updateButtons();
        }
    }

    form.addEventListener("submit", event => {
        event.preventDefault();
        void changePlan(true);
    });

    cancelButton.addEventListener("click", () => {
        void changePlan(false);
    });

    dateInput.addEventListener("input", () => {
        void checkSelectedDate();
    });

    void checkSelectedDate();
})();
