var MobilePlugin = {
   IsMobile: function()
   {
	  return /Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(navigator.userAgent);
   },
   



    CheckOrientation: function(){
        var orientation = (screen.orientation || {}).type || screen.mozOrientation || screen.msOrientation;

		// screen.orientation.lock("landscape-primary");
		     
    },
   
   
   

};  
mergeInto(LibraryManager.library, MobilePlugin);