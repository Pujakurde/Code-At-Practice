
package myservlets;

import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import jakarta.servlet.http.HttpSession;

import java.io.IOException;
import java.util.ArrayList;

@WebServlet("/addtocart")
public class AddToCartServlet extends HttpServlet {

    private static final long serialVersionUID = 1L;

    protected void doGet(HttpServletRequest request,
            HttpServletResponse response)
            throws ServletException, IOException {

        doPost(request, response);
    }

    protected void doPost(HttpServletRequest request,
            HttpServletResponse response)
            throws ServletException, IOException {

        String productId = request.getParameter("product");

        if (productId == null || productId.isBlank()) {
            response.sendRedirect("home");
            return;
        }

        int pid;

        try {
            pid = Integer.parseInt(productId);
        } catch (NumberFormatException e) {
            response.sendError(HttpServletResponse.SC_BAD_REQUEST,
                    "Invalid product ID");
            return;
        }

        HttpSession session = request.getSession();

        ArrayList<Integer> cart =
            (ArrayList<Integer>) session.getAttribute("cart");

        if (cart == null) {
            cart = new ArrayList<Integer>();
        }

        cart.add(pid);

        session.setAttribute("cart", cart);

        response.sendRedirect("viewcart");
    }
}
