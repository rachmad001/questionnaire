.NET Web API with MySQL & WebSockets
A simple guide to set up and run this project.

⚙️ Setup & Run
1. Configure Database
Open appsettings.json and set your MySQL connection string.

...
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=your_db_name;user=your_username;password=your_password;"
  }
...

2. Restore Dependencies
Open your terminal in the project folder and run:

dotnet restore

3. Run the API
Start the application with this command:

dotnet run

The API will now be running. Note the port number from the terminal output (e.g., http://localhost:5000).

🔌 Connect to WebSocket
Use any WebSocket client to connect to the server.

URL: ws://localhost:<port>/ws

(Replace <port> with the port your application is running on)

Browser Console Example:
// Replace 5000 with your actual port
let socket = new WebSocket("ws://localhost:5000/ws");

socket.onopen = () => {
  console.log("WebSocket connected!");
  socket.send("Hello from client!");
};

socket.onmessage = (event) => {
  console.log("Server says:", event.data);
};
