const express = require('express');
const app = express.Router();

app.get("/",(request,response)=>{
    response.send("Get call received for /Admin")
})

app.post("/",(request,response)=>{
    response.send("Post call received for /Admin")
})

app.put("/",(request,response)=>{
    response.send("Put call received for /Admin")
})

app.delete("/",(request,response)=>{
    response.send("Delete call received for /Admin")
})

module.exports=app;