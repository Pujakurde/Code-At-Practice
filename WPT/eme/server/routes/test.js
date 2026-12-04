const mysql =require('mysql2');
const config = require('config');
const express = require('express');
const app = express.Router();

const connectiondetails=config.get("connectionDetails");

const executeQuery=(queryText,request,response)=>{
    var connection=mysql.createConnection(connectiondetails);
    connection.query(queryText,(error,result)=>{
        if(error==null){
            response.send(result);
        }
        else{
            response.send(error);
        }
        connection.end();

    }) 
}
app.get("/",(request,response)=>{
    const queryText =`Select * from books`;
    executeQuery(queryText,request,response);
})


app.post("/",(request,response)=>{
    const title=request.body.title;
    const description=request.body.description;
    const queryText =`insert into books(title,description)
    values('${title}','${description}')`;
    executeQuery(queryText,request,response);
})

app.put("/:id",(request,response)=>{
    const id=request.params.id;
    const title=request.body.title;
    const description=request.body.description;
    const queryText =`update books
    set title ='${title}',
    description='${description}'
    where id='${id}'`;
    executeQuery(queryText,request,response);
})

app.delete("/:id",(request,response)=>{
    const id=request.params.id;
    
    const queryText =`delete from books where id='${id}'`;
    executeQuery(queryText,request,response);
})

module.exports =app;