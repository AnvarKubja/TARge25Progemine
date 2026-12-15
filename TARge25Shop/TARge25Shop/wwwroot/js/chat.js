//tuleb teha funktsioonid, mis kutsuvad vaates esile muutused
//nimedeks ReceiveMessage ja see on seotud elementId messageList
//järgmine on seotud elementId-ga sendButton

//sendButtoni all on elementId-d userInput, messageInput ja sendMessage

var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();

document.getElementById("sendButton").disabled = true;

connection.on("ReceiveMessage", function(user, message) {
    var li = document.createElement("li");
    document.getElementById("messageList").appendChild(li);
    li.textContent = `${user} says: ${message}`;
})

connection.start().then(function () {
    document.getElementById("sendButton").disabled = false;
}).catch(function(err) {
    return console.error(err.toString());
});

document.getElementById("sendButton").addEventListener("click", function(event){
    const user = document.getElementById("userInput").value;
    const message = document.getElementById("messageInput").value;

    connection.invoke("SendMessage", user, message).catch(function(err) {
        return console.error(err.toString());
    });

    event.preventDefault();
})