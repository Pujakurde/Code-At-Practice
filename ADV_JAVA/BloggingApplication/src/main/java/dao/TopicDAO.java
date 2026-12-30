package dao;

import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.util.ArrayList;
import java.util.List;
import com.mysql.cj.jdbc.MysqlDataSource;
import entities.Topic;

public class TopicDAO {
	MysqlDataSource ds;
	
	public TopicDAO(MysqlDataSource ds) {
		this.ds = ds;
	}
	
	public List<Topic> getAllTopics() {
		List<Topic> list = new ArrayList<>();
		try (Connection con = ds.getConnection(); 
			 PreparedStatement ps = con.prepareStatement("select * from topic")) {
			ResultSet rs = ps.executeQuery();
			while(rs.next()) {
				Topic topic = new Topic(rs.getInt(1), rs.getString(2), rs.getString(3), rs.getString(4));
				list.add(topic);
			}
			rs.close();
		} catch(Exception e) {
			e.printStackTrace();
		}
		return list;
	}

	public boolean saveTopic(Topic t) {
		boolean flag = false;
		try (Connection con = ds.getConnection();
			 PreparedStatement ps = con.prepareStatement("insert into topic(name, `desc`, uid) values(?,?,?)")) {
			ps.setString(1, t.getName());
			ps.setString(2, t.getDesc());
			ps.setString(3, t.getUserid());
			if (ps.executeUpdate() > 0) flag = true;
		} catch (Exception e) {
			e.printStackTrace();
		}
		return flag;
	}
}
