document.addEventListener("DOMContentLoaded", () => {

    const signUpButton = document.getElementById('signUp');
    const signInButton = document.getElementById('signIn');
    const container = document.getElementById('container');

    if (signUpButton && signInButton && container) {

        signUpButton.addEventListener('click', () => {
            container.classList.add("right-panel-active");
        });

        signInButton.addEventListener('click', () => {
            container.classList.remove("right-panel-active");
        });

    } else {
        console.warn("Auth elements not found in DOM");
    }
    window.authUI = {
        showRegister: () => {
            const container = document.getElementById("container");
            if (!container) {
                console.warn("Auth elements not found in DOM");
                return;
            }
            container.classList.add("right-panel-active");
        },

        showLogin: () => {
            const container = document.getElementById("container");
            if (!container) {
                console.warn("Auth elements not found in DOM");
                return;
            }
            container.classList.remove("right-panel-active");
        }
    };

});
