@echo off
copy /Y "fixtures\existing-log.json" "existing-session.log" >nul || exit /b 1
MIREAConfigManagment.exe "fixtures\vfs-basic.json" "user@pc:~$ " "existing-session.log" ^
    "fixtures\startup-environment.txt"
