// import require packages
const mysql = require('mysql');
const express = require('express');
const cors = require('cors');
const config = require('config');
const jwt = require('jsonwebtoken');

//import route files
const empRoutesDetails = require('./routes/emps')
const adminRoutesDetails = require('./routes/admin')
const customerRoutesDetails = require('./routes/customer') 
const authRoutes = require('./routes/auth')

//create express app
const app = express();
//middleware to handle CORS and JSON request body parsing
app.use(cors());
app.use(express.json());
//middleware log incoming request details
app.use((request, response, next)=>{

   if(request.url.includes('login')){
    next();
   }
   else
   {
        if(request.headers.authorization!=undefined)
        {
        let authheadercontent  = request.headers.authorization;
        // let authheadercontent  = "bearer <TOKEN>" 
        let authheadercontentAfterSplit =  
                authheadercontent.split(' ');
        let tokenReceived = authheadercontentAfterSplit[1];

        let secret = config.get("jwt.secretKey");
        var tokenDecrypted = jwt.verify(tokenReceived,secret )

        //tokenDecrypted.isValidUserLoggedIn was added by us in 
        //auth.js inside POST - LOGIN when token was originally created
        let isUserTokenValid = tokenDecrypted.isValidUserLoggedIn;

        if(isUserTokenValid)
        {
            next();
        }
        else
        {
            response.send({"message" : "token is invalid. pls login"})
        }
    }
    else
    {
         response.send({"message" : "auth token not found. pls login"})
    }
   }

});

//login route
app.use("/login", authRoutes)
//employee routes
app.use('/emps', empRoutesDetails);
//admin routes
app.use('/admin', adminRoutesDetails);

app.use('/customers', customerRoutesDetails);

//get the backend port from configuration file
const port = config.get("applicationPort");
//start the server
app.listen(port, ()=>{console.log("Server Started..")});