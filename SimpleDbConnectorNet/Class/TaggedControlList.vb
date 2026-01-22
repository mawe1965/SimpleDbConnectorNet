Public Class TaggedControlList

    '''<summary>
    '''Finds all tagged controls in a collection of controls with children
    '''</summary>
    ''' <remarks>
    ''' Only controlles wich have a Tag propperty wich has more then 0 characters are added.
    ''' all controls are found also controls in panels and groupboxes etc. 
    ''' </remarks>
    ''' <param name="CtrlCollection">Object that contains controls like a form or a panel</param>
    ''' <param name="ResultColectionInOut">Collection to wich, all controls found, are added</param>
    Public Sub GetTaggedCtrls(ByVal CtrlCollection As Object, ByVal ResultColectionInOut As Collection)

        Try

            For Each Ctrl As Object In CtrlCollection.Controls
                If Ctrl.HasChildren = False Then
                    If Len(Ctrl.tag) > 0 Then
                        ResultColectionInOut.Add(Ctrl)
                    End If
                Else
                    Dim finder As New TaggedControlList
                    finder.GetTaggedCtrls(Ctrl, ResultColectionInOut)
                End If
            Next

        Catch ex As Exception
            MsgBox(ex.Message)
            Exit Sub
        End Try
    End Sub
End Class
