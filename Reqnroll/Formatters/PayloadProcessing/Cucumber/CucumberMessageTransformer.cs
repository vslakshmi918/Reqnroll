using System;
using System.Collections.Generic;
using System.Linq;
using GherkinTypes = global::Gherkin.CucumberMessages.Types;
using IoTypes = global::Io.Cucumber.Messages.Types;
using GherkinCore = global::Gherkin;


namespace Reqnroll.Formatters.PayloadProcessing.Cucumber
{
    /// <summary>
    /// The purpose of this class is to transform Cucumber messages 
    /// from the Gherkin.CucumberMessages.Types namespace 
    /// to the Io.Cucumber.Messages.Types namespace.
    /// 
    /// Once the Gherkin project is updated to directly consume and produce 
    /// Cucumber messages, this class can be removed.
    /// </summary>
    public class CucumberMessageTransformer
    {
        public static IoTypes.Source ToSource(GherkinTypes.Source gherkinSource)
        {
            if (gherkinSource == null) return null;

            return new IoTypes.Source(
                gherkinSource.Uri,
                gherkinSource.Data,
                gherkinSource.MediaType == "text/x.cucumber.gherkin+plain"
                    ? IoTypes.SourceMediaType.TEXT_X_CUCUMBER_GHERKIN_PLAIN
                    : IoTypes.SourceMediaType.TEXT_X_CUCUMBER_GHERKIN_MARKDOWN
            );
        }

        public static IoTypes.GherkinDocument ToGherkinDocument(GherkinTypes.GherkinDocument gherkinDoc)
        {
            if (gherkinDoc == null) return null;

            return new IoTypes.GherkinDocument(
                gherkinDoc.Uri,
                ToFeature(gherkinDoc.Feature),
                ToComments(gherkinDoc.Comments)
            );
        }

        private static IoTypes.Feature ToFeature(GherkinTypes.Feature feature)
        {
            if (feature == null) return null;

            var children = feature.Children.Select(ToFeatureChild).ToList();
            var tags = feature.Tags.Select(ToTag).ToList();

            return new IoTypes.Feature(
                ToLocation(feature.Location),
                tags,
                feature.Language,
                feature.Keyword,
                feature.Name,
                feature.Description,
                children
            );
        }

        private static IoTypes.Location ToLocation(GherkinTypes.Location location)
        {
            if (location == null) return null;
            return new IoTypes.Location(location.Line, location.Column);
        }

        private static IoTypes.Tag ToTag(GherkinTypes.Tag tag)
        {
            if (tag == null) return null;
            return new IoTypes.Tag(ToLocation(tag.Location), tag.Name, tag.Id);
        }

        private static IoTypes.FeatureChild ToFeatureChild(GherkinTypes.FeatureChild child)
        {
            if (child == null) return null;

            return new IoTypes.FeatureChild(
                ToRule(child.Rule),
                ToBackground(child.Background),
                ToScenario(child.Scenario)
            );
        }

        private static IoTypes.Scenario ToScenario(GherkinTypes.Scenario scenario)
        {
            if (scenario == null) return null;

            return new IoTypes.Scenario(
                ToLocation(scenario.Location),
                scenario.Tags.Select(ToTag).ToList(),
                scenario.Keyword,
                scenario.Name,
                scenario.Description,
                scenario.Steps.Select(ToStep).ToList(),
                scenario.Examples.Select(ToExamples).ToList(),
                scenario.Id
            );
        }

        private static IoTypes.Examples ToExamples(GherkinTypes.Examples examples)
        {
            if (examples == null) return null;

            return new IoTypes.Examples(
                ToLocation(examples.Location),
                examples.Tags.Select(ToTag).ToList(),
                examples.Keyword,
                examples.Name,
                examples.Description,
                ToTableRow(examples.TableHeader),
                examples.TableBody.Select(ToTableRow).ToList(),
                examples.Id
            );
        }

        private static IoTypes.TableCell ToTableCell(GherkinTypes.TableCell cell)
        {
            if (cell == null) return null;
            return new IoTypes.TableCell(ToLocation(cell.Location), cell.Value);
        }

        private static IoTypes.TableRow ToTableRow(GherkinTypes.TableRow row)
        {
            if (row == null) return null;
            return new IoTypes.TableRow(
                ToLocation(row.Location),
                row.Cells.Select(ToTableCell).ToList(),
                row.Id
            );
        }

        private static IoTypes.Step ToStep(GherkinTypes.Step step)
        {
            if (step == null) return null;

            return new IoTypes.Step(
                ToLocation(step.Location),
                step.Keyword,
                ToKeyWordType(step.KeywordType),
                step.Text,
                step.DocString == null ? null : ToDocString(step.DocString),
                step.DataTable == null ? null : ToDataTable(step.DataTable),
                step.Id
            );
        }

        private static IoTypes.Background ToBackground(GherkinTypes.Background background)
        {
            if (background == null) return null;

            return new IoTypes.Background(
                ToLocation(background.Location),
                background.Keyword,
                background.Name,
                background.Description,
                background.Steps.Select(ToStep).ToList(),
                background.Id
            );
        }

        private static IoTypes.Rule ToRule(GherkinTypes.Rule rule)
        {
            if (rule == null) return null;

            return new IoTypes.Rule(
                ToLocation(rule.Location),
                rule.Tags.Select(ToTag).ToList(),
                rule.Keyword,
                rule.Name,
                rule.Description,
                rule.Children.Select(ToRuleChild).ToList(),
                rule.Id
            );
        }

        private static IoTypes.RuleChild ToRuleChild(GherkinTypes.RuleChild child)
        {
            if (child == null) return null;

            return new IoTypes.RuleChild(
                ToBackground(child.Background),
                ToScenario(child.Scenario)
            );
        }

        private static List<IoTypes.Comment> ToComments(IReadOnlyCollection<GherkinTypes.Comment> comments)
        {
            if (comments == null) return new List<IoTypes.Comment>();
            return comments.Select(ToComment).ToList();
        }

        private static IoTypes.Comment ToComment(GherkinTypes.Comment comment)
        {
            if (comment == null) return null;
            return new IoTypes.Comment(ToLocation(comment.Location), comment.Text);
        }

        //private static IoTypes.StepKeywordType ToKeyWordType(GherkinTypes.StepKeywordType keywordType)
        //{
        //    return keywordType switch
        //    {
        //        GherkinTypes.StepKeywordType.Context => IoTypes.StepKeywordType.CONTEXT,
        //        GherkinTypes.StepKeywordType.Conjunction => IoTypes.StepKeywordType.CONJUNCTION,
        //        GherkinTypes.StepKeywordType.Action => IoTypes.StepKeywordType.ACTION,
        //        GherkinTypes.StepKeywordType.Outcome => IoTypes.StepKeywordType.OUTCOME,
        //        GherkinTypes.StepKeywordType.Unknown => IoTypes.StepKeywordType.UNKNOWN,
        //        _ => IoTypes.StepKeywordType.UNKNOWN
        //    };
        //}

        private static IoTypes.StepKeywordType ToKeyWordType(GherkinCore.StepKeywordType keywordType)
        {
            return keywordType switch
            {
                GherkinCore.StepKeywordType.Context => IoTypes.StepKeywordType.CONTEXT,
                GherkinCore.StepKeywordType.Conjunction => IoTypes.StepKeywordType.CONJUNCTION,
                GherkinCore.StepKeywordType.Action => IoTypes.StepKeywordType.ACTION,
                GherkinCore.StepKeywordType.Outcome => IoTypes.StepKeywordType.OUTCOME,
                GherkinCore.StepKeywordType.Unknown => IoTypes.StepKeywordType.UNKNOWN,
                _ => IoTypes.StepKeywordType.UNKNOWN
            };
        }


        private static IoTypes.DocString ToDocString(GherkinTypes.DocString docString)
        {
            if (docString == null) return null;
            return new IoTypes.DocString(
                ToLocation(docString.Location),
                docString.MediaType,
                docString.Content,
                docString.Delimiter
            );
        }

        private static IoTypes.DataTable ToDataTable(GherkinTypes.DataTable dataTable)
        {
            if (dataTable == null) return null;
            return new IoTypes.DataTable(
                ToLocation(dataTable.Location),
                dataTable.Rows.Select(ToTableRow).ToList()
            );
        }

        public static List<IoTypes.Pickle> ToPickles(IEnumerable<GherkinTypes.Pickle> pickles)
        {
            if (pickles == null) return new List<IoTypes.Pickle>();
            return pickles.Select(ToPickle).ToList();
        }

        private static IoTypes.Pickle ToPickle(GherkinTypes.Pickle pickle)
        {
            if (pickle == null) return null;

            return new IoTypes.Pickle(
                pickle.Id,
                pickle.Uri,
                pickle.Name,
                pickle.Language,
                pickle.Steps.Select(ToPickleStep).ToList(),
                pickle.Tags.Select(ToPickleTag).ToList(),
                pickle.AstNodeIds.ToList()
            );
        }

        private static IoTypes.PickleTag ToPickleTag(GherkinTypes.PickleTag pickleTag)
        {
            if (pickleTag == null) return null;
            return new IoTypes.PickleTag(pickleTag.Name, pickleTag.AstNodeId);
        }

        private static IoTypes.PickleStep ToPickleStep(GherkinTypes.PickleStep pickleStep)
        {
            if (pickleStep == null) return null;

            return new IoTypes.PickleStep(
                ToPickleStepArgument(pickleStep.Argument),
                pickleStep.AstNodeIds.ToList(),
                pickleStep.Id,
                ToPickleStepType(pickleStep.Type),
                pickleStep.Text
            );
        }

        private static IoTypes.PickleStepArgument ToPickleStepArgument(GherkinTypes.PickleStepArgument pickleStepArgument)
        {
            if (pickleStepArgument == null) return null;

            return new IoTypes.PickleStepArgument(
                ToPickleDocString(pickleStepArgument.DocString),
                ToPickleTable(pickleStepArgument.DataTable)
            );
        }

        //private static IoTypes.PickleStepType ToPickleStepType(GherkinTypes.StepKeywordType pickleStepType)
        //{
        //    return pickleStepType switch
        //    {
        //        GherkinTypes.StepKeywordType.Unknown => IoTypes.PickleStepType.UNKNOWN,
        //        GherkinTypes.StepKeywordType.Action => IoTypes.PickleStepType.ACTION,
        //        GherkinTypes.StepKeywordType.Outcome => IoTypes.PickleStepType.OUTCOME,
        //        GherkinTypes.StepKeywordType.Context => IoTypes.PickleStepType.CONTEXT,
        //        _ => IoTypes.PickleStepType.UNKNOWN
        //    };
        //}

        private static IoTypes.PickleStepType ToPickleStepType(GherkinCore.StepKeywordType pickleStepType)
        {
            return pickleStepType switch
            {
                GherkinCore.StepKeywordType.Context => IoTypes.PickleStepType.CONTEXT,
                GherkinCore.StepKeywordType.Action => IoTypes.PickleStepType.ACTION,
                GherkinCore.StepKeywordType.Outcome => IoTypes.PickleStepType.OUTCOME,

                // Gherkin might give Conjunction, but Io has no CONJUNCTION → safest is treat it as CONTEXT
                GherkinCore.StepKeywordType.Conjunction => IoTypes.PickleStepType.CONTEXT,

                _ => IoTypes.PickleStepType.UNKNOWN
            };
        }


        private static IoTypes.PickleDocString ToPickleDocString(GherkinTypes.PickleDocString pickleDocString)
        {
            if (pickleDocString == null) return null;
            return new IoTypes.PickleDocString(pickleDocString.MediaType, pickleDocString.Content);
        }

        private static IoTypes.PickleTable ToPickleTable(GherkinTypes.PickleTable pickleTable)
        {
            if (pickleTable == null) return null;
            return new IoTypes.PickleTable(pickleTable.Rows.Select(ToPickleTableRow).ToList());
        }

        private static IoTypes.PickleTableRow ToPickleTableRow(GherkinTypes.PickleTableRow pickleTableRow)
        {
            if (pickleTableRow == null) return null;
            return new IoTypes.PickleTableRow(
                pickleTableRow.Cells.Select(ToPickleTableCell).ToList()
            );
        }

        private static IoTypes.PickleTableCell ToPickleTableCell(GherkinTypes.PickleTableCell pickleTableCell)
        {
            if (pickleTableCell == null) return null;
            return new IoTypes.PickleTableCell(pickleTableCell.Value);
        }
    }
}
