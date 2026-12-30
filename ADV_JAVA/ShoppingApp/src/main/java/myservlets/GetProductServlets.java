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
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;


@WebServlet("/getproducts")
public class GetProductServlets extends HttpServlet {
	private static final long serialVersionUID = 1L;
	Connection con;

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
		int catId = Integer.parseInt(request.getParameter("catid"));

		PreparedStatement ps = null;
		ResultSet rs = null;

		RequestDispatcher rd = request.getRequestDispatcher("/header");
		rd.include(request, response);

		try {
			
			ps = con.prepareStatement("select * from product where cat_id = ?");
			ps.setInt(1, catId);
			rs = ps.executeQuery();

			out.print("<h2>Select Product:</h2>");
			out.print("<form action='addtocart' method='post'>");

			out.print("<select name='product'>");

			while (rs.next()) {
			    out.print("<option value='" + rs.getInt("p_id") + "'>"
			        + rs.getString("p_name") + "</option>");
			}

			out.print("</select>");

			out.print("<br/><br/>");

			out.print("<input type='submit' value='Add to Cart'/>");

			out.print("</form>");
			
			while (rs.next()) {
				out.print("<option value='" + rs.getInt("p_id") + "'>" + rs.getString("p_name") + "</option>");
			}
			out.print("</select>");
			out.print("<br/><br/><a href='home'>Back to Categories</a>");
		} catch (Exception e) {
			e.printStackTrace();
		} finally {
			try {
				if (rs != null) rs.close();
				if (ps != null) ps.close();
			} catch (SQLException e) {
				e.printStackTrace();
			}
		}

		RequestDispatcher fr = request.getRequestDispatcher("/footer");
		fr.include(request, response);
	}
}
