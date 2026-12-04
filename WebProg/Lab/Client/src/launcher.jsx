import { Link, Route, Routes } from 'react-router-dom';
import logo from './assets/logo.svg'
import Home from './home';
import AboutUs from './about';
import ContactUs from './contact';
import NotFound from './notfound';
import Dashboard from './dashboard';
import Login from './Login';
import ProtectedRoute from './protectedRoutes';
import '../node_modules/bootstrap/dist/css/bootstrap.min.css';
function Launcher() 
{
    console.log("launcher render")
    return (<>
                <img src={logo} alt="logo" className='img-fluid' sizes='small' height={100} width={100} />
                <hr></hr>
                <Link to={"home"}>Home</Link> { " |  "}
                <Link to={"contact"}>Contact</Link> { " |  "}
                <Link to={"about"}>About Us</Link> { " |  "}
                <Link to={"db"}>Dashboard</Link> { " |  "}
                <hr></hr>
                <Routes>
                    <Route path='/' element={<Home/>}/>
                    <Route path='/home' element={<Home/>}/>
                    <Route path='/contact' element={<ContactUs/>}/>
                    <Route path='/about' element={<AboutUs/>}/>
                    <Route path='/login' element={<Login/>}/>

                    <Route path='/db'  
                     element={<ProtectedRoute>
                        <Dashboard/>
                    </ProtectedRoute>}/>
                    
                    <Route path='*' element={<NotFound/>}/>
                </Routes>
            </>);
}

export default Launcher;