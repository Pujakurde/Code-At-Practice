import { useEffect, useState } from "react";
import axios from "axios";
import { replace, useNavigate } from "react-router-dom";

function Login() {
  const [credentials,setCredentials]=useState({username: "",password : ""});
  const [message,setMessage]=useState("");
  const navigate =useNavigate();

  useEffect(()=>{
    if(message!=""){
      setTimeout(()=>{
        setMessage("");
      },3000);
    }
  },[message]);

  const OnTextChange=(args)=>{
    var copyofCredentials ={...credentials};
    copyofCredentials[args.target.name]=args.target.value;
    setCredentials(copyofCredentials);
  }

  const SignIn=()=>{
    axios.post(`http://127.0.0.1:9998/login`,credentials)
    .then((result)=>{
      if(result.data.jwt != undefined &&
        result.data.jwt !=null
      ){
        //success store token
        console.log(result.data.jwt);
        sessionStorage.setItem("token",result.data.jwt);
        navigate("/db",{replace:true});
      }
      else{
        //failure show message
        console.log(result.data.message);
        setMessage(result.data.message);
      }
    })
    .catch((error)=>{
      setMessage("something went wrong");
      console.log(error);
    })
  }


  return (
    <>
      <div
        classname="table-responsive">
          <table classname="table table-bordered">
            <tbody>
              <tr>
                <td>User Name</td>
                <td>
                  <input classname="form-field"
                  type="text" name="username"
                  value ={credentials.username}
                  onChange={OnTextChange}/>
                </td>
              </tr>
              <tr>
                <td>Password</td>
                <td>
                  <input classname="form-field"
                  type="password" name="password"
                  value ={credentials.password}
                  onChange={OnTextChange}/>
                </td>
              </tr>

              <tr>
                <td colSpan={2}>
                  <button className="btn btn-primary" 
                  onClick ={SignIn}
                  >Sign In</button>
                </td>
              </tr>
            </tbody>
          </table>
          <div className="alert alter-warning">
              {message}
          </div>
      </div>
    </>
  );
}
export default Login;