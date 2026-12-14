//tuleb teha funktsioonid, mis kutsuvad vaates esile muutused
//nimedeks ReceiveMessage ja see on seotud elementId messageList
//järgmine on seotud elementId-ga sendButton

//sendButtoni all on elementId-d userInput, messageInput ja sendMessage

function ReceiveMessage(user, message) {
        const li = document.createElement("li");
        li.textContent = `${user}: ${message}`;
        document.getElementById("messageList").appendChild(li);
    }

    function sendMessage(user, message) {
        ReceiveMessage(user, message);
    }

    document.getElementById("sendButton").addEventListener("click", function(event) {
        const user = document.getElementById("userInput").value;
        const message = document.getElementById("messageInput").value;

        sendMessage(user, message);

        event.preventDefault();
    });