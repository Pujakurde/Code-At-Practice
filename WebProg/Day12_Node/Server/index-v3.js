const mysql=require('mysql2');
const config=require('config');
const express=require('express');
//express is a framework for building web applications in Node.js
//create an instance of express application
const app=express();

//middleware json parser
app.use(express.json());

// const connection=mysql.createConnection({
//     host:config.get("localhost"),
//     database:config.get("demodb"),
//     user:config.get("root"),
//     password:config.get("Success@1234#")
// })


const connectionDetails=config.get("connectionDetails");
const applicationPort=config.get("applicationPort");

//get is used to retrieve data from the server
app.get("/emps",(request,response)=>{
    //tells the client that the response body contains JSON data
    response.setHeader("content-type","application/json");
    let connection=mysql.createConnection(connectionDetails);
    let queryText=`select * from emp`;
    connection.query(queryText,(err,result)=>{
        if(err==null){
            console.log(result);
            response.send(result)
        }
        else{
            console.log(err);
            response.send({"message":"Something went wrong"});
        }
        //close the connection to the database
        connection.end();
    })
})

//insert data into the database
app.post("/emps",(request,response)=>{
    response.setHeader("content-type","application/json");
    let connection=mysql.createConnection(connectionDetails);
    let queryText =`INSERT INTO EMP(name,address) VALUES('${request.body.name}','${request.body.address}')`;
    connection.query(queryText,(err,result)=>{
        if(err==null){
            console.log(result);
            response.send(result)
        }
        else{
            console.log(err);
            response.send({"message":"Something went wrong"});
        }
        //close the connection to the database
        connection.end();
    })
})

//update data in the database
//:id is a url parameter
app.put("/emps/:id",(request,response)=>{
    response.setHeader("content-type","application/json");
    let connection=mysql.createConnection(connectionDetails);
    let queryText =`UPDATE EMP SET name='${request.body.name}', address='${request.body.address}' WHERE id=${request.params.id}`;
    connection.query(queryText,(err,result)=>{
        if(err==null){
            console.log(result);
            response.send(result)
        }
        else{
            console.log(err);
            response.send({"message":"Something went wrong"});
        }
        //close the connection to the database
        connection.end();
    })
})

app.delete("/emps/:id",(request,response)=>{
    response.setHeader("content-type","application/json");
    let connection=mysql.createConnection(connectionDetails);
    let queryText =`DELETE FROM EMP WHERE id=${request.params.id}`;
    connection.query(queryText,(err,result)=>{
        if(err==null){
            console.log(result);
            response.send(result)
        }
        else{
            console.log(err);
            response.send({"message":"Something went wrong"});
        }
        //close the connection to the database
        connection.end();
    })
})

app.listen(applicationPort,()=>{
    console.log("Server is running on port " + applicationPort);
})