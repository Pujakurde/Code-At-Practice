package listen;

import java.sql.Connection;
import java.sql.DriverManager;

import jakarta.servlet.ServletContext;
import jakarta.servlet.ServletContextEvent;
import jakarta.servlet.ServletContextListener;
import jakarta.servlet.annotation.WebListener;

@WebListener
public class ShoppingAppListener implements ServletContextListener{
	Connection con;

	public void contextDestroyed(ServletContextEvent sce) {
		try {
			if(con!=null) {
				con.close();
			}
			System.out.print("Connection Closed.");
		}
		
		catch(Exception e) {
			e.printStackTrace();
		}
	}
	
	public void contextInitialized(ServletContextEvent sce) {
		ServletContext ctx = sce.getServletContext();
		String driver=ctx.getInitParameter("driverClass");
		String jdbcurl = ctx.getInitParameter("jdbcUrl");
		String user =ctx.getInitParameter("dbUser");
		String pwd =ctx.getInitParameter("dbPassword");
		 
		try {
			Class.forName("com.mysql.cj.jdbc.Driver");
			con = DriverManager.getConnection(jdbcurl,user, pwd);
			

			ctx.setAttribute("connection", con);
			System.out.println("Connection established");
			//System.out.println("con is set as ctx level attribute");
		}
		catch(Exception e) {
			e.printStackTrace();
		}
	}
}
