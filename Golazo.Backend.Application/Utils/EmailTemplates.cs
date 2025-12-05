namespace Golazo.Backend.Application.Utils
{
    public class EmailTemplates
    {
        public static string GetPasswordResetEmail(string otp)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='UTF-8'>
  <title>Password Reset</title>
</head>
<body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
  <table width='100%' cellspacing='0' cellpadding='0'
         style='max-width: 600px; margin: auto; background: #ffffff; border-radius: 8px; box-shadow: 0 2px 6px rgba(0,0,0,0.1);'>
    <!-- Banner Section -->
    <tr>
      <td style='padding: 0; text-align: center;'>
        <img src='https://5b69bc390d.imgdist.com/pub/bfra/8gm6ftwo/oos/p4i/kgi/Header.png'
             alt='TCCD Header'
             style='display: block; width: 100%; max-width: 600px; border-top-left-radius: 8px; border-top-right-radius: 8px;' />
      </td>
    </tr>

    <!-- Content Section -->
    <tr>
      <td style='padding: 30px; text-align: center;'>
        <h2 style='color: #2c3e50;'>Reset Your Password</h2>
        <p style='font-size: 16px; color: #555;'>Your password reset code is:</p>
        <h3 style='color: #e74c3c;'>{otp}</h3>
        <p style='font-size: 14px; color: #777;'>Please use this code to reset your password.</p>
        <p style='font-size: 14px; color: #777;'>This code will expire in 10 minutes.</p>

        <hr style='margin: 30px 0; border: none; border-top: 1px solid #eee;' />
        <p style='font-size: 14px; color: #777;'>Thank you,<br/>TCCD HR Team</p>
      </td>
    </tr>
  </table>
</body>
</html>
";
        }
        public static string GetAdminApprovalEmail(string firstName, string role, string loginPageLink, int currentYear)
        {
            return $@"<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Golazo Account Approved</title>
    <style>
        body {{
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f4f4f4;
        }}
        .container {{
            width: 100%;
            max-width: 600px;
            margin: 0 auto;
            background-color: #ffffff;
            border-radius: 8px;
            overflow: hidden;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        }}
        .header {{
            background-color: #004d40; /* Dark Teal/Green - Primary Color */
            color: #ffffff;
            padding: 20px;
            text-align: center;
            font-size: 24px;
            font-weight: bold;
        }}
        .content {{
            padding: 30px;
            line-height: 1.6;
            color: #333333;
            text-align: center;
        }}
        .button {{
            display: inline-block;
            background-color: #00796b; /* Accent Color */
            color: #ffffff !important;
            padding: 12px 25px;
            margin: 25px 0;
            border-radius: 4px;
            text-decoration: none;
            font-weight: bold;
            font-size: 16px;
        }}
        .footer {{
            background-color: #eeeeee;
            color: #777777;
            padding: 20px;
            text-align: center;
            font-size: 12px;
            border-top: 1px solid #dddddd;
        }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            &#9989; Account Successfully Approved!
        </div>

        <div class=""content"">
            <h2>Congratulations, {firstName}!</h2>
            
            <p>We are pleased to inform you that your account on the <strong>Golazo</strong> platform has been reviewed and <strong>approved</strong>.</p>
            
            <p>Your authority level is set to: <strong>{role}</strong>.</p>

            <p>You can now log in and begin using the platform:</p>

            <a href=""{loginPageLink}"" class=""button"">
                Log In to Golazo
            </a>

            <p style=""margin-top: 30px; font-size: 14px;"">
                If you have any questions regarding your account or authority level, please contact the Site Administrator.
            </p>
        </div>

        <div class=""footer"">
            <p>&copy; {currentYear} Golazo Platform.</p>
            <p>The official match reservation system for the Egyptian Federation Association (EFA).</p>
        </div>
    </div>
</body>
</html>";
        }
        public static string GetApprovalEmail(string name)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='UTF-8'>
  <title>Account Approved</title>
</head>
<body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
  <table width='100%' cellspacing='0' cellpadding='0'
         style='max-width: 600px; margin: auto; background: #ffffff; border-radius: 8px; box-shadow: 0 2px 6px rgba(0,0,0,0.1);'>
    <!-- Banner Section -->
    <tr>
      <td style='padding: 0; text-align: center;'>
        <img src='https://5b69bc390d.imgdist.com/pub/bfra/8gm6ftwo/oos/p4i/kgi/Header.png'
             alt='TCCD Header'
             style='display: block; width: 100%; max-width: 600px; border-top-left-radius: 8px; border-top-right-radius: 8px;' />
      </td>
    </tr>
    <!-- Content Section -->
    <tr>
      <td style='padding: 30px; text-align: center;'>
        <h2 style='color: #2c3e50;'>Account Verified</h2>
        <p style='font-size: 16px; color: #555;'>Dear {name},</p>
        <p style='font-size: 16px; color: #555;'>Your account has been successfully approved and verified. You can now access all features of the TCCD platform.</p>
        <hr style='margin: 30px 0; border: none; border-top: 1px solid #eee;' />
        <p style='font-size: 14px; color: #777;'>Thank you,<br/>TCCD HR Team</p>
      </td>
    </tr>
  </table>
</body>
</html>";
        }

        public static string GetRejectionEmail(string name)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='UTF-8'>
  <title>Account Rejected</title>
</head>
<body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
  <table width='100%' cellspacing='0' cellpadding='0'
         style='max-width: 600px; margin: auto; background: #ffffff; border-radius: 8px; box-shadow: 0 2px 6px rgba(0,0,0,0.1);'>
    <!-- Banner Section -->
    <tr>
      <td style='padding: 0; text-align: center;'>
        <img src='https://5b69bc390d.imgdist.com/pub/bfra/8gm6ftwo/oos/p4i/kgi/Header.png'
             alt='TCCD Header'
             style='display: block; width: 100%; max-width: 600px; border-top-left-radius: 8px; border-top-right-radius: 8px;' />
      </td>
    </tr>
    <!-- Content Section -->
    <tr>
      <td style='padding: 30px; text-align: center;'>
        <h2 style='color: #e74c3c;'>Account Rejected</h2>
        <p style='font-size: 16px; color: #555;'>Dear {name},</p>
        <p style='font-size: 16px; color: #555;'>We regret to inform you that your account could not be approved.</p>
        <p style='font-size: 14px; color: #777;'>If you have any questions, please contact our support team.</p>
        <hr style='margin: 30px 0; border: none; border-top: 1px solid #eee;' />
        <p style='font-size: 14px; color: #777;'>Thank you,<br/>TCCD HR Team</p>
      </td>
    </tr>
  </table>
</body>
</html>";
        }
        public static string GetRegistrationEmail(string otpCode, int otpExpiryMinutes, int currentYear, string websiteLink)
        {
            return $@"
<!DOCTYPE html>
<html lang=""en"">
  <head>
    <meta charset=""UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <title>Golazo Account Verification</title>
    <style>
      body {{
        font-family: Arial, sans-serif;
        margin: 0;
        padding: 0;
        background-color: #f4f4f4;
      }}
      .container {{
        width: 100%;
        max-width: 600px;
        margin: 0 auto;
        background-color: #ffffff;
        border-radius: 8px;
        overflow: hidden;
        box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
      }}
      .header {{
        background-color: #004d40; /* Dark Teal/Green - Professional Look */
        color: #ffffff;
        padding: 20px;
        text-align: center;
        font-size: 24px;
        font-weight: bold;
      }}
      .content {{
        padding: 30px;
        line-height: 1.6;
        color: #333333;
        text-align: center;
      }}
      .otp-box {{
        background-color: #e0f2f1; /* Light Teal Background */
        border: 1px solid #00796b;
        padding: 15px;
        margin: 25px 0;
        border-radius: 4px;
        display: inline-block;
      }}
      .otp-code {{
        font-size: 36px;
        font-weight: bold;
        color: #004d40;
        letter-spacing: 5px;
        user-select: all; /* Allows easy copying */
      }}
      .cta-text {{
        font-size: 16px;
        margin-top: 20px;
      }}
      .footer {{
        background-color: #eeeeee;
        color: #777777;
        padding: 20px;
        text-align: center;
        font-size: 12px;
        border-top: 1px solid #dddddd;
      }}
      .logo {{
        max-width: 150px;
        margin-bottom: 15px;
      }}
    </style>
  </head>
  <body>
    <div class=""container"">
      <div class=""header"">&#9917; Golazo - EFA Match Reservation</div>

      <div class=""content"">
        <h2>Welcome to Golazo!</h2>
        <p>
          Thank you for registering to reserve tickets for the Egyptian Premier
          League matches.
        </p>

        <p>
          To activate your account and ensure your identity, please use the
          following **One-Time Password (OTP)**:
        </p>

        <div class=""otp-box"">
          <span class=""otp-code""> {otpCode} </span>
        </div>

        <p class=""cta-text"">
          Please enter this code on the verification page to complete your
          registration.
        </p>

        <p style=""color: #d32f2f; font-weight: bold"">
          This code is valid for {otpExpiryMinutes} minutes and should not
          be shared.
        </p>
      </div>

      <div class=""footer"">
        <p>&copy; {currentYear} Golazo Platform. All rights reserved.</p>
        <p>
          Operated in coordination with the Egyptian Federation Association
          (EFA).
        </p>
        <p>
          <a
            href=""{websiteLink}""
            style=""color: #004d40; text-decoration: none""
            >Visit our website</a
          >
        </p>
      </div>
    </div>
  </body>
</html>
";
        }
    }
}