<%@ page language="java" contentType="text/html; charset=UTF-8" pageEncoding="UTF-8"%>
<%@ taglib uri="jakarta.tags.core" prefix="c" %>
<!DOCTYPE html>
<html>
<head><meta charset="UTF-8"><title>Home</title></head>
<body>
	<h1>Welcome to Blogging</h1>
	<c:choose>
		<c:when test="${not empty sessionScope.userid}">
			<p>Logged in as: <b>${sessionScope.userid}</b> | <a href="login">Logout</a></p>
		</c:when>
		<c:otherwise>
			<p><a href="login.jsp">Login</a> to create topics or add comments.</p>
		</c:otherwise>
	</c:choose>

	<a href="alltopics">View All Topics</a> <br/>
	<a href="getcomments">View All Comments</a> <br/>
	<a href="addtopic">Create New Topic</a> <br/>
	<a href="addcomment">Add New Comment</a> <br/>
</body>
</html>
