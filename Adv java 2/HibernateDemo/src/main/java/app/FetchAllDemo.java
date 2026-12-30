package app;



import java.util.List;

import org.hibernate.Session;

import org.hibernate.SessionFactory;

import org.hibernate.cfg.Configuration;

import entities.Emp;



public class FetchAllDemo {

    public static void main(String[] args) {

        Configuration cfg = new Configuration().configure();

        SessionFactory sf = cfg.buildSessionFactory();

        Session session = sf.openSession();



        // HQL query to fetch all records from Emp entity

        List<Emp> empList = session.createQuery("from Emp", Emp.class).getResultList();



        System.out.println("EMPNO | ENAME | JOB | SAL | DEPTNO");

        System.out.println("------------------------------------");

        for (Emp e : empList) {

            System.out.println(

                e.getEmpno() + " | " + 

                e.getEname() + " | " + 

                e.getJob() + " | " + 

                e.getSal() + " | " + 

                e.getDeptno()

            );

        }



        session.close();

        sf.close();

    }

}