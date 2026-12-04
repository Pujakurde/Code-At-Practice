const express=require('express');
const jwt =require('jsonwebtoken');
const config=require('config');

const app=express.Router();


const checkCredentialsWithDatabase=(username,password)=>{
    //compare username and password against database table -Users 
    return(username=="test"&& password =="test@123");
}

app.post("/",(request,response)=>{
    var isCredentialValid=
    checkCredentialsWithDatabase
    (request.body.username,
    request.body.password);

    if(isCredentialValid){
        //create token and return in response
        //1: Get secret key from config file default.json
        var secretKey=config.get("jwt.secretKey");

        //2: Create a payload

        var payload ={
            username: request.body.username,
            isUserLoggedIn:true,
            whenUserLoggedIn: new Date(),
            browserDetails: request.headers['user-agent'],
            role: "roleReceivedFromDB"

        };
    
        //3: Create a jwt tokaen using sign method of jwt

        var token =jwt.sign(payload,secretKey);
        
        //4: send respnse to end client
        response.send({"jwt":token});
    }
    else{
        //"message" is also oky
        response.send({message:"Invalid Credentials"});
    }

})
module.exports=app;