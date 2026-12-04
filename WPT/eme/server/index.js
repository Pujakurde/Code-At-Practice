/*
express() creates the server application.
express.json() reads JSON data sent from React.
cors() enables permitted cross-origin requests.
app.use("/test", testRoutes) connects your routes.
app.listen(9999) starts the server on port 9999.
*/

const express = require('express');
const cors = require('cors');

const testRoutes = require('./routes/test');

const app = express();

app.use(express.json());
app.use(cors());

app.use("/test", testRoutes);

app.listen(9999, () => {
    console.log("Server started!");
});