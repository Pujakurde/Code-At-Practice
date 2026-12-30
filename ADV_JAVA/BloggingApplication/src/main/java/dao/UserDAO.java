package dao;

import java.sql.Connection;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import com.mysql.cj.jdbc.MysqlDataSource;

public class UserDAO {
	MysqlDataSource ds;

	public UserDAO(MysqlDataSource ds) {
		this.ds = ds;
	}

	public boolean checkLogin(String uid, String password) {
		boolean valid = false;
		try (Connection con = ds.getConnection();
			 PreparedStatement ps = con.prepareStatement("select * from users where uid=? and password=?")) {
			ps.setString(1, uid);
			ps.setString(2, password);
			ResultSet rs = ps.executeQuery();
			if (rs.next()) valid = true;
		} catch (Exception e) {
			e.printStackTrace();
		}
		return valid;
	}
}
