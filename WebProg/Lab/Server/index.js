const express =require('express');
const config =require('config');
const jwt =require('jsonwebtoken');
const cors =require('cors');

const empsRoutes=require('./routes/emps');
const adminRoutes=require('./routes/admin');
const loginRoutes=require('./routes/auth');


const app =express();
app.use(cors());
app.use(express.json());

//middleware function
app.use((request,response,next)=>{
    if(request.url.includes('login')){
        //if user asked for login let user logged in allow login route
        next();
    }
    //if anything else check jwt first
    else
    {
        if(request.headers.authorization!=null
            && request.headers.authorization!=undefined)
        {
            //check valid
            //1:Split token(authorization header) by space as token will have format : 
            // "bearer <token>"
            //array like ["bearer","token"]- we will need token(array[1])
            var arr = request.headers.authorization.split(' ');
            var tokenReceived =arr[1];

            //2: get secret key
            var secretKey=config.get("jwt.secretKey");

            //3:Decrypt the token to find more details about user/payload.
            var payload =jwt.verify(tokenReceived,secretKey);

            //4:Check if user is logged in from the payload
            if(payload.isUserLoggedIn==true){
                next();
            }
            else{
                response.send({message:"Invalid Token"});
            }


        }
        else{
            response.send({message:"Please Login and Get Token"});
        }
    }
})
app.use("/login",loginRoutes);
app.use("/emps",empsRoutes);
app.use("/admin",adminRoutes);

const applicationPort=config.get("applicationPort");
app.listen(applicationPort,()=>{console.log('Server started')});