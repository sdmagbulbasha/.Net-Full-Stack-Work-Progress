
// Get HTML elements using DOM selectors

let registerForm = document.getElementById("registerForm");

let nameInput = document.getElementById("name");
let usernameInput = document.getElementById("username");
let emailInput = document.getElementById("email");
let passwordInput = document.getElementById("password");
let confirmPasswordInput = document.getElementById("confirmPassword");

let message = document.getElementById("message");


// PROPERTY WAY OF EVENT HANDLING

// onchange event
nameInput.onchange = function() {
    console.log("Name changed:", nameInput.value);
};


// ATTRIBUTE WAY OF EVENT HANDLING

// This function is called from the HTML using onkeydown
function showKeyMessage(event) {
    console.log("Keyboard key pressed:", event.key);
}

// This function is called from HTML using onmouseover
function changeHeadingColor() {
    document.querySelector("h1").style.color = "blue";
}


// EVENT LISTENER WAY

registerForm.addEventListener("submit", function(event) {

    // Prevent form from refreshing the page
    event.preventDefault();

    // Read input values
    let name = nameInput.value.trim();
    let username = usernameInput.value.trim();
    let email = emailInput.value.trim();
    let password = passwordInput.value;
    let confirmPassword = confirmPasswordInput.value;


    // Validate empty fields
    if (
        name === "" ||
        username === "" ||
        email === "" ||
        password === "" ||
        confirmPassword === ""
    ) {
        message.textContent = "Please fill all fields!";
        message.style.color = "red";
        return;
    }


    // Check password length
    if (password.length < 6) {
        message.textContent = "Password must contain at least 6 characters";
        message.style.color = "red";
        return;
    }


    // Check password matching
    if (password !== confirmPassword) {
        message.innerHTML = "Passwords do not match!";
        message.style.color = "red";
        return;
    }


    // Check whether username already exists
    let existingUser = localStorage.getItem("registeredUser");

    if (existingUser !== null) {

        let user = JSON.parse(existingUser);

        if (user.username === username) {
            message.textContent = "Username already exists!";
            message.style.color = "red";
            return;
        }
    }


    // Store user details in object
    let newUser = {
        name: name,
        username: username,
        email: email,
        password: password
    };


    // Store details in Local Storage
    localStorage.setItem(
        "registeredUser",
        JSON.stringify(newUser)
    );


    // Display success message
    message.textContent = "Registration successful!";
    message.style.color = "green";


    // Create a new HTML element using DOM
    let success = document.createElement("p");

    success.textContent = "Your account has been created.";

    document.querySelector(".container").appendChild(success);


    console.log("User registered successfully");

    // Navigate to login page
    setTimeout(function() {
        window.location.href = "login.html";
    }, 1000);

});


// CLICK EVENT USING PROPERTY WAY
// Demonstration of onclick

let heading = document.querySelector("h1");

heading.onclick = function() {
    console.log("Registration heading clicked!");
};


// Demonstration of removeItem()
// Removes only the registered user
function removeRegisteredUser() {
    localStorage.removeItem("registeredUser");
}

// Demonstration of clear()
// WARNING: This removes ALL local storage data for this origin.
// Use only when intentionally clearing everything.
function clearAllLocalStorage() {
    localStorage.clear();
}
