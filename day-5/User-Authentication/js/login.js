
// Get HTML elements

let loginForm = document.getElementById("loginForm");

let usernameInput = document.getElementById("username");
let passwordInput = document.getElementById("password");

let message = document.getElementById("message");


// CLICK EVENT USING addEventListener()

let loginButton = document.querySelector("button");

loginButton.addEventListener("click", function() {
    console.log("Login button clicked!");
});


// FORM EVENT USING addEventListener()

loginForm.addEventListener("submit", function(event) {

    event.preventDefault();

    // Get entered values
    let username = usernameInput.value.trim();
    let password = passwordInput.value;


    // Check empty fields
    if (username === "" || password === "") {

        message.textContent = "Please enter username and password!";
        message.style.color = "red";

        return;
    }


    // Get registered user from Local Storage
    let storedUser = localStorage.getItem("registeredUser");


    if (storedUser === null) {

        message.textContent = "No registered user found!";
        message.style.color = "red";

        return;
    }


    // Convert JSON string into JavaScript object
    let user = JSON.parse(storedUser);


    // Check username and password
    if (
        username === user.username &&
        password === user.password
    ) {

        // Store login session
        sessionStorage.setItem(
            "loggedInUser",
            JSON.stringify({
                username: user.username
            })
        );


        message.textContent = "Login successful!";
        message.style.color = "green";


        console.log("Login successful");

        // Navigate to home page
        window.location.href = "home.html";

    } else {

        message.textContent = "Invalid username or password!";
        message.style.color = "red";

    }

});


// Keyboard event example

usernameInput.addEventListener("keydown", function(event) {

    console.log("Key pressed:", event.key);

});


// Mouse event example

document.querySelector("h1").addEventListener("mouseover", function() {

    this.style.color = "blue";

});


// Demonstration of removeItem()

function removeLoginSession() {
    sessionStorage.removeItem("loggedInUser");
}


// Demonstration of clear()
// WARNING: This removes ALL session storage data for this origin.
function clearAllSessionStorage() {
    sessionStorage.clear();
}
