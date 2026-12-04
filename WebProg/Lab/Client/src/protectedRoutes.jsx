import { Navigate } from "react-router-dom"

function ProtectedRoute(props){
    //loggin and received token
    if(sessionStorage.getItem("token")!=null){
        return<>{props.children}</>

    }
    //redirect to login page
    else{
        return <Navigate to={"/login"}
        replace="true"/>
    }
}

export default ProtectedRoute;