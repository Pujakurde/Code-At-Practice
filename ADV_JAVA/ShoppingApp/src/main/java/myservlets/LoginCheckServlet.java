package myservlets;


import jakarta.servlet.RequestDispatcher;
import jakarta.servlet.ServletConfig;
import jakarta.servlet.ServletContext;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.Cookie;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import jakarta.servlet.http.HttpSession;

import java.io.IOException;
import java.io.PrintWriter;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;

import entities.User;

/**
 * Servlet implementation class LogincheckServlet
 */
@WebServlet("/logincheck")
public class LoginCheckServlet extends HttpServlet {
	private static final long serialVersionUID = 1L;
	Connection con;

	public void init(ServletConfig config) throws ServletException {
		ServletContext ctx = config.getServletContext();
		con = (Connection)ctx.getAttribute("connection");
	}

	protected void doGet(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		doPost(request, response);
	}

	protected void doPost(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		response.setContentType("text/html");
		
		PrintWriter out = response.getWriter();
		String uid = request.getParameter("uid");
		String pwd = request.getParameter("pwd");
		PreparedStatement ps = null;
		ResultSet rs = null;
		try {
			ps = con.prepareStatement("select * from users where u_id = ? and password = ?");
			ps.setString(1, uid);
			ps.setString(2, pwd);
			rs = ps.executeQuery();
			if(rs.next()) {
				//out.print("<h2> Login is successful </h2>");
				//1. delete the cookie - loginerror
				Cookie [] allcookies = request.getCookies();
				if(allcookies != null) {
					for(Cookie c : allcookies) {
						if(c.getName().equals("loginerror")) {
							c.setMaxAge(0);
							response.addCookie(c);
						}
					}
				}
				
				//2. logging the request
				
				
				//3. read all the data from rs and create user instance
				 // user - session level attribute
				User user = new User(rs.getString(1),rs.getString(3),rs.getString(5),rs.getString(6),rs.getString(7) );
				HttpSession session = request.getSession();
				session.setAttribute("loggedinuser", user);
				
				//4. forward
				RequestDispatcher rd = request.getRequestDispatcher("/home");
				rd.forward(request, response);
			}
			else {
				//out.print("<h2> Login is failed </h2>");
				//cookie - loginerror
				Cookie cookie = new Cookie("loginerror","Invalid_credentials");
				response.addCookie(cookie);
				response.sendRedirect("/ShoopingApp/login.jsp");
			}
		}
		catch(Exception e) {
			e.printStackTrace();
		}
		finally {
			try {
				rs.close();
				ps.close();
			} catch (SQLException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			}
			
		}
	}

}
