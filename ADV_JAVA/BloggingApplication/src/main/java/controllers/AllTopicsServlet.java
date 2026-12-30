package controllers;

import java.io.IOException;
import java.util.List;
import com.mysql.cj.jdbc.MysqlDataSource;
import dao.TopicDAO;
import entities.Topic;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.*;

@WebServlet("/alltopics")
public class AllTopicsServlet extends HttpServlet {
	protected void doGet(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		MysqlDataSource ds = (MysqlDataSource) getServletContext().getAttribute("datasource");
		TopicDAO tdao = new TopicDAO(ds);
		List<Topic> list = tdao.getAllTopics();
		request.setAttribute("topiclist", list);
		request.getRequestDispatcher("topics.jsp").forward(request, response);
	}
}
