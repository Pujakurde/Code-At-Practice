package myservlets;

import jakarta.servlet.ServletConfig;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import jakarta.servlet.http.HttpSession;

import java.io.IOException;
import java.io.PrintWriter;

@WebServlet("/confirm")
public class ConfirmServlet extends HttpServlet {
	private static final long serialVersionUID = 1L;
       
  
    public ConfirmServlet() {
        super();
        
    }

	public void init(ServletConfig config) throws ServletException {
		
	}

	
	protected void doGet(HttpServletRequest request,
	        HttpServletResponse response)
	        throws ServletException, IOException {

	    response.setContentType("text/html");

	    PrintWriter out = response.getWriter();

	    HttpSession session = request.getSession(false);

	    if (session == null ||
	        session.getAttribute("cart") == null) {

	        out.print("<h2>Your cart is empty!</h2>");
	        out.print("<a href='home'>Continue Shopping</a>");
	        return;
	    }

	    out.print("<h2>Order Confirmed Successfully!</h2>");
	    out.print("<h3>Thank you for shopping with us.</h3>");

	    session.removeAttribute("cart");

	    out.print("<a href='home'>Continue Shopping</a>");
	}
	protected void doPost(HttpServletRequest request,
	        HttpServletResponse response)
	        throws ServletException, IOException {

	    doGet(request, response);
	}

}
