Planning on the project of password length checker

looked over examples on the task definition

decided on the last examle to check for password length
started to plan on how to execute

generate a string of text to verify the length of it if its within of a set length to appear as secure
also add in a check to actually verify if the user added in atleast 1 char in the prompt.
as in examle:

if password is < 10 characters long it will show as not secure
else if it is => than 10 it will show as secure

log
Did first attempt at code. (failed due to not beeing able to use .length on my string variable).
fixed the mistake in the code due to me writing "length" instead of "Length" discovered due to a google search.
did my first test of the input of "test1" - tested correctly to display the short answer.
did my 2nd test of the input of "thispasswordhastobelongenough" and it returned the password seems to be long enough to be considered strong.
noticed it returned the short answer while no input. changed the if statement to only give results if password is <=>10 but not 0?
verified with a test to see that it did indeed return just the "enter a password to check" and terminate.
