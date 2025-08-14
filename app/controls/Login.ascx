<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Login.ascx.cs" Inherits="Controls_Login"  %><link rel="stylesheet" href="https://www.w3schools.com/w3css/4/w3.css">
    <link rel="stylesheet" href="https://www.w3schools.com/lib/w3-theme-black.css">
    <!--<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">-->

    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css">
 <%--   <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.2.1/jquery.min.js"></script>--%>
    <style>
	
       .container{
    display: flex;
    align-content: center;
    justify-content: center;
    align-items: center;
    position: relative;
    top: 12%;
    height:70%;
    background-color: white;
    width: 25%;
    float: right;
    right: 25px;
    border-radius:8px;
   
}

       .app-min-lg .container {
    width: 25%;
    height: 70%;
}



    .logo{
  /* The image used */
  min-height: 600px;

  /* Center and scale the image nicely */
  background-position: center;
  background-repeat: no-repeat;
  background-size: cover;
  position: relative;
}
    .app-bootstrap:not(.has-navbar-static-top) {
    padding-top: 0;
    padding-bottom:0;
}
 
 .app-min-md .carousel-indicators {

    display: none;
}      

.ui-mobile [data-role=page], .ui-page{
    position:static;
    padding-top:0px !important
}

.app-page-content{
    height:100%
}
</style>  
        
<div data-app-role="page" data-content-framework="bootstrap">
        <div style="width: 100%; display: flex; justify-content: right ; padding: 20px;position: absolute;
    z-index: 1;">
        <input id="login-user-name" type="text" placeholder="Username" class="form-control"  style="width: 150px; margin-right: 10px; padding: 8px; border-radius: 5px;">
        <input id="login-password" type="password" placeholder="Password" class="form-control"  style="width: 150px; margin-right: 10px; padding: 8px; border-radius: 5px;">
        <button id="login-button" class="btn btn-primary"   style="padding: 8px 15px; font-size: 14px;">
            <b>Sign in</b>
        </button>
    </div>  
        <!-- Main jumbotron for a primary marketing message or call to action -->
      
             <img src="./images/EDM_Latest.jpg" style="width:100%; height:85%;" />
               
                <!-- Wrapper for slides -->
                <!--  <div class="carousel-inner">
                    <div class="item active" style="height:350px">

                        <img class="mySlides" src="./images/bcimg.jpg" style="width:50%;height:100%" /> 
                        <img class="mySlides" src="./images/bcimg89.jpg" style="width:50%;height:100%" /> 
                        <img class="mySlides" src="./images/EDM_1.jpg" style="width:50%;height:100%" /> 						
                       
                   <!-- <div class="container"> -->
				   <script>
var myIndex = 0;
carousel();

function carousel() {
  var i;
  var x = document.getElementsByClassName("mySlides");
  for (i = 0; i < x.length; i++) {
    x[i].style.display = "none";  
  }
  myIndex++;
  if (myIndex > x.length) {myIndex = 1}    
  x[myIndex-1].style.display = "block";  
  setTimeout(carousel, 3000); // Change image every 3 seconds
}
</script>

        <!-- Main Slider -->

    <!-- Line -->
        <hr />
    <!-- Line -->
	
	
                <!-- <div style="width:100%;">
                    <div style="width:90%;margin: 0px 10px;">  
                        <img src="./images/elite-logo1.jpg" style="width: 50%;height: 50%;position: relative;left: 28%;" /> 
                         <br />
                        <br />                       
                                             
                        <div class="form-group">
                            <input id="login-user-name" type="text" placeholder="Username" class="form-control" autocapitalize="off">
                        </div>
                        <br />                                 
                        <div class="form-group">
                            <input id="login-password" type="password" placeholder="Password" class="form-control">
                        </div>
                        <br />
                        <div class="form-group" style="width:100%;">
                        <button id="login-button" class="btn btn-success" style="background-color:#0072C6;color:white;width: 100%;">SIGN IN</button>
                            <br />
                        <br />
                            <br />
                               <br />
                        <br />
                            <br />

                            <p style="text-align:center;">Version: V3.01 </p>
                            </div>                        
                    </div>
                </div> -->
                <!--/.navbar-collapse -->
          <!--  </div>     -->                  
                       
                    </div>
                    
                </div>

              

               </div>               
            
            
        </div>
   





    <script type="text/javascript">
        (function () {
            var resources = Web.MembershipResources.Messages;

            function performLogin(username, password) {

                var userNameElem = $('#login-user-name'),
                    passwordElem = $('#login-password');

                if (!username)
                    username = userNameElem.val();
                if (!password)
                    password = passwordElem.val();

                if (!username)
                    $app.alert(resources.BlankUserName, function () {
                        userNameElem.focus();
                    });
                else if (!password)
                    $app.alert(resources.BlankPassword, function () {
                        passwordElem.focus();
                    });
                else
                    $app.login(username, password, true,
                        function () {
                            setTimeout(function() {
                              $app._navigated = true;
                              // Option #1 - navigate to the protected page specified in ReturnUrl 
                              //var returnUrl = window.location.href.match(/\?ReturnUrl=(.+)$/);
                              //window.location.replace(returnUrl && decodeURIComponent(returnUrl[1]) || __baseUrl);

                              // Option #2 - always allow the app to choose the landing page after the successful login
                              window.location.replace(__baseUrl);
                            });
                        },
                        function () {
                            $app.alert(resources.InvalidUserNameAndPassword, function () {
                                userNameElem.focus();
                            });
                        });
                return false;
            }

            $(document)
                .on('click', '#login-button', function () {
                    performLogin();
                })
                .on('click', '#admin-login', function () {
                    performLogin('admin', 'admin123%');
                })
                .on('click', '#user-login', function () {
                    performLogin('user', 'user123%');
                })
                .on('keydown', 'input', function (event) {
                    if (event.which == 13) {
                        event.preventDefault();
                        performLogin();
                        return false;
                    }
                });
        })();
    </script>

            