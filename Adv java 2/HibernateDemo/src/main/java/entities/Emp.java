
package entities;

import java.math.BigDecimal;
import java.time.LocalDate;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "emp")
public class Emp {

    @Id
    @Column(name = "EMPNO")
    private int empno;

    @Column(name = "ENAME", length = 10)
    private String ename;

    @Column(name = "JOB", length = 9)
    private String job;

    @Column(name = "MGR")
    private Integer mgr;

    @Column(name = "HIREDATE")
    private LocalDate hiredate;

    @Column(name = "SAL", precision = 7, scale = 2)
    private BigDecimal sal;

    @Column(name = "COMM", precision = 7, scale = 2)
    private BigDecimal comm;

    @Column(name = "DEPTNO")
    private Integer deptno;

    // Default constructor
    public Emp() {
        super();
    }

    // Parameterized constructor

	public Emp(int empno, String ename, String job,
	           Integer mgr, LocalDate hiredate,
	           BigDecimal sal, BigDecimal comm,
	           Integer deptno) {
	
	    super();
	
	    this.empno = empno;
	    this.ename = ename;
	    this.job = job;
	    this.mgr = mgr;
	    this.hiredate = hiredate;
	    this.sal = sal;
	    this.comm = comm;
	    this.deptno = deptno;
	}


    public int getEmpno() {
        return empno;
    }

    public void setEmpno(int empno) {
        this.empno = empno;
    }

    public String getEname() {
        return ename;
    }

    public void setEname(String ename) {
        this.ename = ename;
    }

    public String getJob() {
        return job;
    }

    public void setJob(String job) {
        this.job = job;
    }

    public Integer getMgr() {
        return mgr;
    }

    public void setMgr(Integer mgr) {
        this.mgr = mgr;
    }

    public LocalDate getHiredate() {
        return hiredate;
    }

    public void setHiredate(LocalDate hiredate) {
        this.hiredate = hiredate;
    }

    public BigDecimal getSal() {
        return sal;
    }

    public void setSal(BigDecimal sal) {
        this.sal = sal;
    }

    public BigDecimal getComm() {
        return comm;
    }

    public void setComm(BigDecimal comm) {
        this.comm = comm;
    }

    public Integer getDeptno() {
        return deptno;
    }

    public void setDeptno(Integer deptno) {
        this.deptno = deptno;
    }
}
