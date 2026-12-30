
package app;

import java.math.BigDecimal;
import java.time.LocalDate;

import org.hibernate.Session;
import org.hibernate.SessionFactory;
import org.hibernate.Transaction;
import org.hibernate.cfg.Configuration;

import entities.Emp;

public class SaveDemo {

    public static void main(String[] args) {

        // Create Emp object
        // Save object as record with Hibernate

        Configuration cfg = new Configuration().configure();
        SessionFactory sf = cfg.buildSessionFactory();


		Emp emp = new Emp(
		    1112,
		    "Puja",
		    "manager",
		    7566,
		    LocalDate.now(),
		    new BigDecimal("7000.00"),
		    new BigDecimal("999.00"),
		    10
		);


        // Emp saved in emp table
        Session session = sf.openSession();

        Transaction tr = session.beginTransaction();

        session.persist(emp);

        tr.commit();

        System.out.println("Emp saved in table");

        session.close();
        sf.close();
    }
}
