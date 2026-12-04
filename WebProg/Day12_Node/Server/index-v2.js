const express =require("express");
const app= express();

//middleware to parse JSON bodies
//client sends JSON data in the request body, we need to parse it into JS object
//request is received and final response is sent to the client
//app.use(): Registers middleware function(s) at the application level
app.use((request,response,next)=>{

    //writes data to the response 
    response.write("Hiii");
    //response.end();
    //moves to the next middleware function in the stack
    next();
})

app.use((request,response,next)=>{
    response.write("Bye");
    //complete the response and send it to the client
    response.end();
})

app.listen(9999,()=>{
    console.log("Server is running on port 9999");
})