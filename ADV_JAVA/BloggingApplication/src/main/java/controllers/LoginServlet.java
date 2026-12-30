package controllers;

import java.io.IOException;
import com.mysql.cj.jdbc.MysqlDataSource;
import dao.UserDAO;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.*;

@WebServlet("/login")
public class LoginServlet extends HttpServlet {
	protected void doPost(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		String uid = request.getParameter("userid");
		String pwd = request.getParameter("password");
		MysqlDataSource ds = (MysqlDataSource) getServletContext().getAttribute("datasource");
		UserDAO udao = new UserDAO(ds);

		if (udao.checkLogin(uid, pwd)) {
			HttpSession session = request.getSession();
			session.setAttribute("userid", uid);
			response.sendRedirect("home.jsp");
		} else {
			request.setAttribute("msg", "Invalid User ID or Password");
			request.getRequestDispatcher("login.jsp").forward(request, response);
		}
	}

	protected void doGet(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		request.getSession().invalidate();
		response.sendRedirect("home.jsp");
	}
}
