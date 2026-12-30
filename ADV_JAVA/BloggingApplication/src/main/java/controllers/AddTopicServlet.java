package controllers;

import java.io.IOException;
import com.mysql.cj.jdbc.MysqlDataSource;
import dao.TopicDAO;
import entities.Topic;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.*;

@WebServlet("/addtopic")
public class AddTopicServlet extends HttpServlet {
	protected void doGet(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		if (request.getSession().getAttribute("userid") == null) {
			response.sendRedirect("login.jsp");
			return;
		}
		request.getRequestDispatcher("addTopic.jsp").forward(request, response);
	}

	protected void doPost(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		String uid = (String) request.getSession().getAttribute("userid");
		if (uid == null) {
			response.sendRedirect("login.jsp");
			return;
		}
		String name = request.getParameter("name");
		String desc = request.getParameter("desc");
		MysqlDataSource ds = (MysqlDataSource) getServletContext().getAttribute("datasource");
		TopicDAO tdao = new TopicDAO(ds);
		tdao.saveTopic(new Topic(0, name, desc, uid));
		response.sendRedirect("alltopics");
	}
}
