package entities;

public class Comment {
	private int cid;
	private String text;
	private int topicid;
	private String userid;

	public Comment() {
		super();
	}

	public Comment(int cid, String text, int topicid, String userid) {
		super();
		this.cid = cid;
		this.text = text;
		this.topicid = topicid;
		this.userid = userid;
	}

	public int getCid() { return cid; }
	public void setCid(int cid) { this.cid = cid; }
	public String getText() { return text; }
	public void setText(String text) { this.text = text; }
	public int getTopicid() { return topicid; }
	public void setTopicid(int topicid) { this.topicid = topicid; }
	public String getUserid() { return userid; }
	public void setUserid(String userid) { this.userid = userid; }
}
