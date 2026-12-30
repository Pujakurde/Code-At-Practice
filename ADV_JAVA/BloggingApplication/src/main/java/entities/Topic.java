package entities;

public class Topic {
	private int topicid;
	private String name;
	private String desc;
	private String userid;
	
	public Topic() {
		super();
	}

	public Topic(int topicid, String name, String desc, String userid) {
		super();
		this.topicid = topicid;
		this.name = name;
		this.desc = desc;
		this.userid = userid;
	}

	public int getTopicid() { return topicid; }
	public void setTopicid(int topicid) { this.topicid = topicid; }
	public String getName() { return name; }
	public void setName(String name) { this.name = name; }
	public String getDesc() { return desc; }
	public void setDesc(String desc) { this.desc = desc; }
	public String getUserid() { return userid; }
	public void setUserid(String userid) { this.userid = userid; }
}
