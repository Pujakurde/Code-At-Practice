package controllers;

import java.io.IOException;
import java.util.List;
import com.mysql.cj.jdbc.MysqlDataSource;
import dao.CommentDAO;
import entities.Comment;
import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.*;

@WebServlet("/getcomments")
public class CommentsServlet extends HttpServlet {
	protected void doGet(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
		MysqlDataSource ds = (MysqlDataSource) getServletContext().getAttribute("datasource");
		CommentDAO cdao = new CommentDAO(ds);
		String tidStr = request.getParameter("topicid");
		List<Comment> list;

		if (tidStr != null && !tidStr.isEmpty()) {
			int tid = Integer.parseInt(tidStr);
			list = cdao.getCommentsByTopic(tid);
			request.setAttribute("selectedTopicId", tid);
		} else {
			list = cdao.getAllComments();
		}

		request.setAttribute("commentlist", list);
		request.getRequestDispatcher("comments.jsp").forward(request, response);
	}
}
