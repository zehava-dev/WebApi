// Must match the server's default for the PasswordStrong setting.
const MIN_PASSWORD_SCORE = 3

let num = 0
const checkPassword = async () => {


    const password = document.querySelector("#password").value

    try {
        const response = await fetch('api/Password', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(password)
        });


        if (response.ok) {
            const res = await response.json();

            const prog = document.querySelector("#prog")
            prog.value = res
            num = res;

            if (res < MIN_PASSWORD_SCORE) {
                alert("your password is low ")
            }


        }
        else {
            throw Error("error")
        }


    }

    catch (e) {
        alert(e.message)
    }




}
const title = document.querySelector(".title");
const updateDetails = document.querySelector(".updateDetails");
const details = document.querySelector(".details");

const User = sessionStorage.getItem("currentUser");
const nameUser1 = JSON.parse(User).firstName;
const lastName1 = JSON.parse(User).lastName;
const email1 = JSON.parse(User).email;
const id = JSON.parse(User).id;

title.textContent = "hi!" +" "+ nameUser1;

const writeTheUser = () => {
    details.style.display = "block"

    const name3 = document.querySelector("#name")
    const lastName3 = document.querySelector("#lastName")
    const email3 = document.querySelector("#email")

    name3.value = nameUser1;
    lastName3.value = lastName1;
    email3.value = email1;




}
const put = async () => {
    const firstName = document.querySelector("#name").value
    const lastName = document.querySelector("#lastName").value
    const email = document.querySelector("#email").value
    const password = document.querySelector("#password").value
    

    console.log(email)

    const user = {
        firstName,
        lastName,
        email,
        password,
        id

        

    };
   
   
    try {
        const response = await fetch(`api/Users/${id}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(user)
        });
        if (!response.ok) {
            throw Error("The update failed. Check the details and the password strength.")
        }

        sessionStorage.setItem("currentUser", JSON.stringify({ id, firstName, lastName, email }));
        window.location.href = "AfterTheUpdate.html";
       

    }

    catch (e) {
        alert(e.message)
    }




}