package dao;

import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.util.ArrayList;
import java.util.List;
import com.mysql.cj.jdbc.MysqlDataSource;
import entities.Comment;

public class CommentDAO {
	MysqlDataSource ds;

	public CommentDAO(MysqlDataSource ds) {
		this.ds = ds;
	}

	public List<Comment> getAllComments() {
		List<Comment> list = new ArrayList<>();
		try (Connection con = ds.getConnection();
			 PreparedStatement ps = con.prepareStatement("select * from comments")) {
			ResultSet rs = ps.executeQuery();
			while (rs.next()) {
				list.add(new Comment(rs.getInt(1), rs.getString(2), rs.getInt(3), rs.getString(4)));
			}
		} catch (Exception e) {
			e.printStackTrace();
		}
		return list;
	}

	public List<Comment> getCommentsByTopic(int topicid) {
		List<Comment> list = new ArrayList<>();
		try (Connection con = ds.getConnection();
			 PreparedStatement ps = con.prepareStatement("select * from comments where topicid=?")) {
			ps.setInt(1, topicid);
			ResultSet rs = ps.executeQuery();
			while (rs.next()) {
				list.add(new Comment(rs.getInt(1), rs.getString(2), rs.getInt(3), rs.getString(4)));
			}
		} catch (Exception e) {
			e.printStackTrace();
		}
		return list;
	}

	public boolean saveComment(Comment c) {
		boolean flag = false;
		try (Connection con = ds.getConnection();
			 PreparedStatement ps = con.prepareStatement("insert into comments(text, topicid, uid) values(?,?,?)")) {
			ps.setString(1, c.getText());
			ps.setInt(2, c.getTopicid());
			ps.setString(3, c.getUserid());
			if (ps.executeUpdate() > 0) flag = true;
		} catch (Exception e) {
			e.printStackTrace();
		}
		return flag;
	}
}
