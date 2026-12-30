<%@ page language="java" contentType="text/html; charset=UTF-8" pageEncoding="UTF-8"%>
<%@ taglib uri="jakarta.tags.core" prefix="c" %>
<!DOCTYPE html>
<html>
<head><meta charset="UTF-8"><title>All Topics</title></head>
<body>
	<h1>All Topics</h1>
	<ul>
		<c:forEach var="topic" items="${topiclist}">
			<li>
				<a href="getcomments?topicid=${topic.topicid}">${topic.name}</a> 
				- ${topic.desc} (by ${topic.userid})
			</li>
		</c:forEach>
	</ul>
	<br/>
	<a href="addtopic">Add New Topic</a> | <a href="home.jsp">Home</a>
</body>
</html>
