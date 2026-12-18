// Save transfers are local only. A .silt file is the same text string copied by the native clients.
mergeInto(LibraryManager.library,{
    SiltBackup: function(text,id) {
        var blob=new Blob([UTF8ToString(text)],{type:'text/plain;charset=utf-8'});
        var uri=URL.createObjectURL(blob),a=document.createElement('a');
        a.href=uri;
        a.download='Gannet-Career-'+id+'.silt';
        document.body.appendChild(a);a.click();a.remove();
        setTimeout(function(){URL.revokeObjectURL(uri);},30000);
    },
    SiltOpenBackup: function() {
        var input=document.createElement('input');
        input.type='file';input.accept='.silt,.txt,text/plain';
        input.onchange=function(){
            function finish(text) {SendMessage('Gannet Basin','ReceiveBackup',text);}
            if(!input.files || !input.files[0] || input.files[0].size>131072){finish('');return;}
            var file=new FileReader();
            file.onload=function(){finish(String(file.result));};
            file.onerror=function(){finish('');};
            file.readAsText(input.files[0]);
        };
        input.click();
    }
});
