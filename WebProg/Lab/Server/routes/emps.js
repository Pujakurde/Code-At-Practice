const config =require('config');
const mysql =require('mysql2');

const express = require('express');
const app = express.Router();

const connectiondetails=config.get("connectionDetails");

const executeQuery=(queryText,request,response)=>{
    var connection =mysql.createConnection(connectiondetails);
    
    connection.query(queryText,(error,result)=>{
        console.log(result);
        console.log(error);
        if(error==null){
            response.send(result);
        }
        else{
            response.send(error);
        }
        connection.end();
    })
}
app.get('/',(request,response)=>{
    var queryText=`select * from emp`;
    executeQuery(queryText,request,response);
    //response.send("Get request received for emps");
})

app.post('/',(request,response)=>{
    // console.log(request.headers);
    // console.log(request.body);
    var Name=request.body.Name;
    var Address =request.body.Address;
    var queryText=`insert into emp(Name,Address)
    values('${Name}','${Address}')`;
    executeQuery(queryText,request,response);
    console.log(queryText);
    //response.send("Post request rceived for emps");
})

app.put('/:No',(request,response)=>{

    var No = request.params.No;
    var Name = request.body.Name;
    var Address = request.body.Address;

    var queryText =
    `update emp
     set Name='${Name}', Address='${Address}'
     where No='${No}'`;

    executeQuery(queryText,request,response);

    console.log(queryText);
    //response.send("Put request rceived for emps");
})

app.delete('/:No',(request,response)=>{
    
    var No = request.params.No;
    var queryText=`delete from emp where no='${No}'`;
    executeQuery(queryText,request,response);
    //response.send("Delete request rceived for emps");
})

//exports the app object
module.exports=app;