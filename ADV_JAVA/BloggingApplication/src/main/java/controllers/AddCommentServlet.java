package controllers;

import java.io.IOException;
import com.mysql.cj.jdbc.MysqlDataSource;
import dao.CommentDAO;
import dao.TopicDAO;
import entities.Comment;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.*;

@WebServlet("/addcomment")
public class AddCommentServlet extends HttpServlet {
	protected void doGet(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		if (request.getSession().getAttribute("userid") == null) {
			response.sendRedirect("login.jsp");
			return;
		}
		MysqlDataSource ds = (MysqlDataSource) getServletContext().getAttribute("datasource");
		request.setAttribute("topiclist", new TopicDAO(ds).getAllTopics());
		request.getRequestDispatcher("addComment.jsp").forward(request, response);
	}

	protected void doPost(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		String uid = (String) request.getSession().getAttribute("userid");
		if (uid == null) {
			response.sendRedirect("login.jsp");
			return;
		}
		int topicid = Integer.parseInt(request.getParameter("topicid"));
		String text = request.getParameter("text");
		MysqlDataSource ds = (MysqlDataSource) getServletContext().getAttribute("datasource");
		new CommentDAO(ds).saveComment(new Comment(0, text, topicid, uid));
		response.sendRedirect("getcomments?topicid=" + topicid);
	}
}
