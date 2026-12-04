import axios from "axios";
import {useNavigate} from "react-router-dom"
import { useEffect } from "react";
import { useState } from "react";

function Dashboard() {
  const [emps,setEmps]=useState([]);
  const [emp,setEmp]=useState({No:0,Name:"",Address:""});
  const [message,setMessage]=useState("");

  const token =sessionStorage.getItem("token");
  var url ='http://127.0.0.1:9998/emps';

  useEffect(()=>{
    if(message!=""){
      setTimeout(()=>{
        setMessage("");
      },3000);
    }
  },[message]);

  const getData=()=>{
    axios.get(url,{headers:{Authorization:`bearer ${token}`}})
    .then((result)=>{
      console.log(result.data);
      setEmps(result.data);
    })
    .catch(error=>{
      console.log(error);
      setMessage("Something went Wrong");
    })
  }

  useEffect(()=>{
    getData();
  },[]);


  const Add=()=>{
    console.log("Added Record Called")
    console.log(emp);

    axios.post(url,emp,{headers:{Authorization:`bearer ${token}`}})
    .then((result)=>{
      console.log(result.data);

      if(result.data.affectedRows>0){
        setMessage("Record added Successfully!");
        setEmp({No:0,Name:"",Address:""});
        getData();
      }
      else{
        setMessage("No Record affected!");
      }
      
    })
    .catch(error=>{
      console.log(error);
      setMessage("Something went Wrong");
    })
  }

  const Update=()=>{
    console.log("Updated Record Called");
    console.log(emp);
    var modifiedUrl=url+"/"+emp.No;
    axios.put(modifiedUrl,emp,{
      headers:
      {Authorization:`bearer ${token}`}
    })
    .then((result)=>{
      console.log(result.data);

      if(result.data.affectedRows>0){
        setMessage("Record Updated Successfully!");
        setEmp({No:0,Name:"",Address:""})
        getData();
      }
      else{
        setMessage("No Record affected!");
      }
      
    })
    .catch(error=>{
      console.log(error);
      setMessage("Something went Wrong");
    })

    
  }

  const Delete=(No)=>{
    console.log("Deleted Record for Number "+ No +" called");
    console.log(emp);
    var modifiedUrl=url+"/"+ No;
    axios.delete(modifiedUrl,{headers:{Authorization:`bearer ${token}`}})
    .then((result)=>{
      console.log(result.data);

      if(result.data.affectedRows>0){
        setMessage("Record Deleted Successfully!");
        getData();
      }
      else{
        setMessage("No Record affected!");
      }
      
    })
    .catch(error=>{
      console.log(error);
      setMessage("Something went Wrong");
    })
    
  }


  const OnTextChange=(args)=>{
    var copyOfEmp={...emp};
    copyOfEmp[args.target.name]=args.target.value;
    setEmp(copyOfEmp);
    
  }
  
  var navigate=useNavigate();
  const Logout=()=>{
    sessionStorage.removeItem("token");
    navigate("/login",{replace:true});
  }

  const [searchText,setSearchText]=useState("");

  

  return (
    <>
      <h1>Welcome to dashboard</h1>
      <button onClick={Logout}>Logout</button>
      <hr></hr>
      <div className="table-responsive">
        <table className="table table-bordered">
          <tbody>
            <tr>
              <td>Name:</td>
              <td>
                <input type="text" 
                  name="Name"
                  value={emp.Name}
                  onChange={OnTextChange}
                  className="form-field"></input>
              </td>
            </tr>
            <tr>
              <td>Address:</td>
              <td>
                <input type="text" 
                name="Address"
                  value={emp.Address}
                  onChange={OnTextChange}
                  className="form-field"></input>
              </td>
            </tr>
            <tr>
              <td>
                <button onClick={Add} 
                className="btn btn-primary">
                Add Record</button>
              </td>
              <td>
                <button onClick={Update} 
                className="btn btn-primary">
                Update Record</button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
      <hr></hr>
      <div className="alert alert-warning">{message}</div>
      <hr></hr>

      <b>Search Record</b>

      <input type= "text" 
      value={searchText}
      onChange={(args)=>{
        setSearchText(args.target.value);
      }}></input>
      <hr></hr>

      <div className="table-responsive">
        <table className="table table-bordered text-center">
          <thead>
            <tr>
              <th>No</th>
              <th>Name</th>
              <th>Address</th>
            </tr>
          </thead>

          <tbody>
            {
              //iterate the array emps
              emps.map((e)=>{
                
                if(searchText==""){
                  return (<tr key={e.No}>
                    <td>{e.No}</td>
                    <td>{e.Name}</td>
                    <td>{e.Address}</td>
                    <td>
                      <button onClick={()=>{setEmp(e)}}
                        className="btn btn-warning">
                        Edit
                      </button>
                      
                      <button onClick={()=>{Delete(e.No)}}
                        className="btn btn-danger">
                        Delete
                      </button>
                    </td>
                  </tr>)
                }
                else{
                  if(e.Name.toLowerCase().includes(searchText.toLowerCase())){
                    return (<tr key={e.No}>
                    <td>{e.No}</td>
                    <td>{e.Name}</td>
                    <td>{e.Address}</td>
                    <td>
                      <button onClick={()=>{setEmp(e)}}
                        className="btn btn-warning">
                        Edit
                      </button>
                      
                      <button onClick={()=>{Delete(e.No)}}
                        className="btn btn-danger">
                        Delete
                      </button>
                    </td>
                  </tr>)
                  }
                }
              })
            }
          </tbody>
        </table>
      </div>


    </>
  );
}
export default Dashboard;
