# Legion SonarQube Community Build skill

Use this skill when the repository is connected to a **self-hosted SonarQube Community Build** instance.

## Requirements

- repository variable: `ENABLE_SONARQUBE=true`
- repository secret: `SONAR_HOST_URL`
- repository secret: `SONAR_TOKEN`

## CI workflow

The GitHub workflow is:

```text
.github/workflows/sonarqube-community.yml
```

## Notes

- This template targets **SonarQube Community Build**, not SonarCloud.
- Coverage integration is optional and can be added later.
- Review project key and project name before first use.
