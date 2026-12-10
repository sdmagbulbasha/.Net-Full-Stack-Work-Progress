
// Get login session from Session Storage

let loggedInUser = sessionStorage.getItem("loggedInUser");


// Check whether user is logged in

if (loggedInUser === null) {

    // Redirect to login page
    window.location.href = "login.html";

} else {

    // Convert JSON string into object
    let loginData = JSON.parse(loggedInUser);

    // Get registered user details
    let storedUser = localStorage.getItem("registeredUser");

    if (storedUser === null) {

        sessionStorage.removeItem("loggedInUser");
        window.location.href = "login.html";

    } else {

        let user = JSON.parse(storedUser);

        // Verify that the session belongs to the registered user
        if (loginData.username !== user.username) {

            sessionStorage.removeItem("loggedInUser");
            window.location.href = "login.html";

        } else {

            // Display welcome message
            document.getElementById("welcome").textContent =
                "Welcome " + user.name + "!";


            // Display user details using innerHTML
            document.getElementById("userDetails").innerHTML =
                "Username: " + user.username +
                "<br>Email: " + user.email;


            console.log("Home page opened successfully");

        }

    }

}


// Logout functionality

let logoutButton = document.getElementById("logoutBtn");

logoutButton.addEventListener("click", function() {

    // Remove login session
    sessionStorage.removeItem("loggedInUser");

    console.log("User logged out");

    // Redirect to login page
    window.location.href = "login.html";

});
