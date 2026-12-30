package listeners;

import java.sql.Connection;

import com.mysql.cj.jdbc.MysqlDataSource;

import jakarta.servlet.ServletContext;
import jakarta.servlet.ServletContextEvent;
import jakarta.servlet.ServletContextListener;
import jakarta.servlet.annotation.WebListener;

@WebListener
public class BlogginAppListener implements ServletContextListener {

	MysqlDataSource ds;
	
	public void contextDestroyed(ServletContextEvent sce) {
		try {
			Connection con= (Connection)sce.getServletContext().getAttribute("dbCon");
			if(con!=null && !con.isClosed()) {
				con.close();
			}
		}
		catch(Exception e){
			e.printStackTrace();
		}
		
		
	}

	@Override
	public void contextInitialized(ServletContextEvent sce) {
		//set data source
		ServletContext ctx = sce.getServletContext();
		ds = new MysqlDataSource();
		ds.setUrl(ctx.getInitParameter("url"));
		ds.setUser(ctx.getInitParameter("user"));
		ds.setPassword(ctx.getInitParameter("password"));
		ctx.setAttribute("datasource", ds);
		System.out.println("data source is created");
	}
	
	

}
