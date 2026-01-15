function login() {

    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;

    fetch("https://localhost:7045/api/auth/login", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            email: email,
            password: password
        })
    })
        .then(res => {
            if (!res.ok) {
                throw new Error("Invalid login");
            }
            return res.json();
        })
        .then(data => {
            // STEP 3: SAVE TOKEN
            localStorage.setItem("token", data.token);

            document.getElementById("msg").innerText = "Login Successful";

            // STEP 4: REDIRECT
            window.location.href = "dashboard.html";
        })
        .catch(err => {
            document.getElementById("msg").innerText = "Login Failed";
        });
}
function register() {

    fetch("https://localhost:7045/api/auth/register", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            name: document.getElementById("name").value,
            email: document.getElementById("email").value,
            password: document.getElementById("password").value
        })
    })
        .then(res => res.text())
        .then(msg => {
            document.getElementById("msg").innerText = msg;
            window.location.href = "login.html";
        });
}

