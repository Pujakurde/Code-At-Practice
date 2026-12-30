package app;

import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.hibernate.Transaction;
import org.hibernate.cfg.Configuration;

import entities.Emp;

public class UpdateDemo {

	public static void main(String[] args) {

		Configuration cfg = new Configuration().configure();   //hibernate.cfg.xml file
		SessionFactory sf =  cfg.buildSessionFactory();  //connection
		
		Session session = sf.openSession();
		Emp emp = session.get(Emp.class, 1112);
		Transaction tr = session.beginTransaction();
		emp.setEname("Vishakha");
		session.merge(emp);    //update query
		tr.commit();
		System.out.println("Emp name modified");
		session.close();
		sf.close(); 
	}

}
