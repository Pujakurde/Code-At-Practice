package myservlets;

import jakarta.servlet.RequestDispatcher;
import jakarta.servlet.ServletConfig;
import jakarta.servlet.ServletContext;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.io.PrintWriter;
import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.sql.Statement;


@WebServlet("/home")
public class HomeServlet extends HttpServlet {
	private static final long serialVersionUID = 1L;
	Connection con;

	@Override
	public void init(ServletConfig config) throws ServletException {
	    super.init(config);
	    ServletContext ctx = config.getServletContext();
	    con = (Connection) ctx.getAttribute("connection");
	}


	protected void doGet(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		doPost(request, response);
	}

	protected void doPost(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		response.setContentType("text/html");
		PrintWriter out = response.getWriter();
		response.setContentType("text/html");
		Statement stmt = null;
		ResultSet rs = null;
		RequestDispatcher rd = request.getRequestDispatcher("/header");
		rd.include(request, response);
		
		try {
			stmt = con.createStatement();
			rs = stmt.executeQuery("select * from category");
			out.print("<h2>All available categories...</h2>");
			while(rs.next()) {
				out.print("<a href='getproducts?catid="+ rs.getInt(1) +"'> "+ rs.getString(2) + "</a>");
				out.print("<br/>");
			}
			//<a href='getproducts?catid=1'> books </a>
		}
		catch(Exception e) {
			e.printStackTrace();
		}
		finally {
			try {
				if(rs!=null) rs.close();
				if(stmt!=null) stmt.close();
			} catch (SQLException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			}	
		}
		RequestDispatcher fr = request.getRequestDispatcher("/footer");
		fr.include(request, response);

		
	}

}
