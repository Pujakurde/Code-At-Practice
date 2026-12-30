package app;



import java.math.BigDecimal;

import java.util.List;

import java.util.Scanner;



import org.hibernate.Session;

import org.hibernate.SessionFactory;

import org.hibernate.cfg.Configuration;

import org.hibernate.query.SelectionQuery;



public class SalaryRangeHQLDemo {

    public static void main(String[] args) {

        Scanner sc = new Scanner(System.in);



        System.out.print("Enter minimum salary: ");

        BigDecimal minSal = sc.nextBigDecimal();



        System.out.print("Enter maximum salary: ");

        BigDecimal maxSal = sc.nextBigDecimal();



        Configuration cfg = new Configuration().configure();

        SessionFactory sf = cfg.buildSessionFactory();

        Session session = sf.openSession();



        // HQL selecting only the empno field (projection)

        String hql = "select e.empno from Emp e where e.sal between :min and :max";



        SelectionQuery<Integer> query = session.createSelectionQuery(hql, Integer.class);

        query.setParameter("min", minSal);

        query.setParameter("max", maxSal);



        List<Integer> empIds = query.getResultList();



        if (empIds.isEmpty()) {

            System.out.println("No employees found in the salary range " + minSal + " to " + maxSal);

        } else {

            System.out.println("Employee IDs in salary range (" + minSal + " - " + maxSal + "):");

            for (Integer id : empIds) {

                System.out.println(id);

            }

        }



        session.close();

        sf.close();

        sc.close();

    }

}

