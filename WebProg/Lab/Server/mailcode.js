const nodemailer = require("nodemailer");

const transporter = nodemailer.createTransport({
  host: "smtp.gmail.com",
  port: 587,
  secure: false,
  auth: {
    user: "pujakurde@gmail.com",
    pass: "wpkf pzeq gown xfxv",
  },
});

 async function sendEmail(to, subject, html) {
  await transporter.sendMail({
    from: "pujakurde@gmail.com",
    to: to,
    subject: subject,
    html: html,
  });
}

sendEmail("harshwardhandumbre@gmail.com", "TEST Mail", "Hello From class through the code.")



