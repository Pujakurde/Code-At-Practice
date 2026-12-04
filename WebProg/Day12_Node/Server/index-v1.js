const express = require('express');
const app = express();

//methods to handle GET, POST, PUT, DELETE requests
app.get("/emps",(request,response)=>{
    response.send("Get request for /emps");

})

app.post("/emps",(request,response)=>{
    response.send("Post request for /emps");

})

app.put("/emps",(request,response)=>{
    response.send("Put request for /emps");

})

app.delete("/emps",(request,response)=>{
    response.send("Delete request for /emps");
})

//  start the server at port 9999
app.listen(9999,()=>{
    console.log("Server is running on port 9999");
})