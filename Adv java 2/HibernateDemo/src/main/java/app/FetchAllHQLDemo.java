package app;



import java.util.List;

import org.hibernate.Session;

import org.hibernate.SessionFactory;

import org.hibernate.cfg.Configuration;

import entities.Emp;



public class FetchAllHQLDemo {

    public static void main(String[] args) {

        Configuration cfg = new Configuration().configure();

        SessionFactory sf = cfg.buildSessionFactory();

        Session session = sf.openSession();



        // HQL query: 'Emp' is the Java entity class name (not the table name 'emp100')

        String hql = "from Emp";

        List<Emp> empList = session.createQuery(hql, Emp.class).getResultList();



        System.out.println("Total Employees: " + empList.size());

        System.out.println("------------------------------------------------------------------");

        System.out.printf("%-8s %-15s %-12s %-12s %-10s %-8s%n", "EMPNO", "ENAME", "JOB", "HIREDATE", "SAL", "DEPTNO");

        System.out.println("------------------------------------------------------------------");



        for (Emp e : empList) {

            System.out.printf("%-8d %-15s %-12s %-12s %-10s %-8s%n",

                    e.getEmpno(),

                    e.getEname(),

                    e.getJob(),

                    e.getHiredate(),

                    e.getSal(),

                    e.getDeptno());

        }



        session.close();

        sf.close();

    }

}