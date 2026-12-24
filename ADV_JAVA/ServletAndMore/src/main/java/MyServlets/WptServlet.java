package MyServlets;

import jakarta.servlet.ServletConfig;
import jakarta.servlet.ServletContext;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebInitParam;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.io.PrintWriter;

@WebServlet(
		urlPatterns = { "/wpt" }, 
		initParams = { 
				@WebInitParam(name = "subject", value = "Web Programming Technologies")
		})
public class WptServlet extends HttpServlet {
	private static final long serialVersionUID = 1L;

	protected void doGet(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		response.setContentType("text/html");
		ServletConfig config = this.getServletConfig(); 
		ServletContext ctx = this.getServletContext();
		String subject = config.getInitParameter("subject");
		String provider = ctx.getInitParameter("provider");
		
		PrintWriter out = response.getWriter();
		out.println("<h3>Subject : " + subject + "</h3>");
		out.println("<h3>Provider : " + provider + "</h3>");
		out.println("<br><a href='index.html'>Back to Syllabus</a>");
	}

	protected void doPost(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		doGet(request, response);
	}
}
