package myservlets;

import jakarta.servlet.RequestDispatcher;
import jakarta.servlet.ServletConfig;
import jakarta.servlet.ServletContext;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import jakarta.servlet.http.HttpSession;

import java.io.IOException;
import java.io.PrintWriter;
import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.ArrayList;


@WebServlet("/viewcart")
public class ViewCartServlet extends HttpServlet {
	private static final long serialVersionUID = 1L;
	Connection con;
	
	public void init(ServletConfig config) throws ServletException {
	    super.init(config);

	    ServletContext ctx = config.getServletContext();
	    con = (Connection) ctx.getAttribute("connection");
	}

	
	protected void doGet(HttpServletRequest request,
	        HttpServletResponse response)
	        throws ServletException, IOException {

	    response.setContentType("text/html");
	    PrintWriter out = response.getWriter();

	    HttpSession session = request.getSession();

	    ArrayList<Integer> cart =
	        (ArrayList<Integer>) session.getAttribute("cart");

	    RequestDispatcher rd = request.getRequestDispatcher("/header");
	    rd.include(request, response);

	    out.print("<h2>Your Shopping Cart</h2>");

	    if (cart == null || cart.isEmpty()) {

	        out.print("<h3>Your cart is empty!</h3>");

	    } else {

	        PreparedStatement ps = null;
	        ResultSet rs = null;

	        try {
	            ps = con.prepareStatement(
	                "select * from product where p_id = ?"
	            );

	            for (Integer pid : cart) {

	                ps.setInt(1, pid);
	                rs = ps.executeQuery();

	                if (rs.next()) {
	                    out.print("<p>");
	                    out.print(rs.getString("p_name"));
	                    out.print("</p>");
	                }

	                if (rs != null) {
	                    rs.close();
	                    rs = null;
	                }
	            }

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
	    }

	    out.print("<br/><a href='home'>Continue Shopping</a>");
	    out.print("<br/><a href='confirm'>Confirm Order</a>");

	    RequestDispatcher fr = request.getRequestDispatcher("/footer");
	    fr.include(request, response);
	}

	
	protected void doPost(HttpServletRequest request,
	        HttpServletResponse response)
	        throws ServletException, IOException {

	    doGet(request, response);
	}

}
