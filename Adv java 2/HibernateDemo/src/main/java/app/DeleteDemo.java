package app;

import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.hibernate.Transaction;
import org.hibernate.cfg.Configuration;
import entities.Emp;

public class DeleteDemo {
    public static void main(String[] args) {
    	Configuration cfg = new Configuration().configure();   //hibernate.cfg.xml file
    	SessionFactory sf = cfg.buildSessionFactory();        //connection

    	Session session = sf.openSession();
    	Emp emp = session.get(Emp.class, 1112);
    	Transaction tr = session.beginTransaction();
    	
    	session.remove(emp);    //delete query
    	tr.commit();
    	System.out.println("Emp record deleted");
    	session.close();
    	sf.close();
    }
}
